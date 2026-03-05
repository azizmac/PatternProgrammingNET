using System;

namespace Task4_Command.Domain
{
    public class CeilingFan
    {
        public FanSpeed Speed { get; private set; } = FanSpeed.Off;
        public void SetSpeed(FanSpeed speed)
        {
            Speed = speed;
            Console.WriteLine($"  Вентилятор: {speed} ({(int)speed}/3)");
        }
    }
}
