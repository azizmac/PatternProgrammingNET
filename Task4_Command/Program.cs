// ЗАДАНИЕ 4: Паттерн Command — пульт + вентилятор + undo

using System;
using Task4_Command.Domain;
using Task4_Command.Infrastructure;

namespace Task4_Command
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Паттерн COMMAND: пульт, вентилятор и Undo\n");

            var remote = new RemoteControl(7);
            var livingLight = new Light("Гостиная");
            var kitchenLight = new Light("Кухня");
            var stereo = new Stereo();
            var fan = new CeilingFan();

            remote.SetCommand(0, new LightOnCommand(livingLight), new LightOffCommand(livingLight));
            remote.SetCommand(1, new LightOnCommand(kitchenLight), new LightOffCommand(kitchenLight));
            remote.SetCommand(2, new StereoOnWithCDCommand(stereo), new StereoOffCommand(stereo));
            remote.SetCommand(3, new FanHighCommand(fan),   new FanOffCommand(fan));
            remote.SetCommand(4, new FanMediumCommand(fan), new FanOffCommand(fan));
            remote.SetCommand(5, new FanLowCommand(fan),    new FanOffCommand(fan));

            Console.WriteLine("Включаем основные устройства:");
            remote.OnButton(0);
            remote.OnButton(1);
            remote.OnButton(2);
            remote.OnButton(3); // вентилятор High

            Console.WriteLine("\nМеняем скорость вентилятора:");
            remote.OnButton(4); // Medium
            remote.OnButton(5); // Low

            Console.WriteLine("\nДемонстрация работы Undo:");
            remote.UndoButton(); // отменяем Low → возвращаем Medium
            remote.UndoButton(); // отменяем Medium → возвращаем High
            remote.UndoButton(); // отменяем High → выкл
            remote.UndoButton(); // отменяем Stereo ON → выкл

            Console.WriteLine("\nДополнительные вызовы Undo:");
            remote.UndoButton(); remote.UndoButton(); remote.UndoButton();
            remote.UndoButton(); // нечего отменять
        }
    }
}
