// ЗАДАНИЕ 5: Паттерн State — поведение монстра в игре
// Состояния: Idle → Patrol ↔ Chase ↔ Attack, любое → Dead

using System;
using Task5_State.Domain;
using Task5_State.Infrastructure;

namespace Task5_State
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Паттерн STATE: поведение монстра\n");

            var orc = new Monster("Орк-страж", new IdleState());

            Console.WriteLine("\nСценарий 1: нормальное поведение");
            orc.Tick();         // Idle → Patrol
            orc.Tick();         // патрулирует
            orc.PlayerSpotted(); // Patrol → Chase
            orc.Tick();         // chase tick
            orc.PlayerClose();  // Chase → Attack
            orc.Tick();         // attack tick
            orc.PlayerFar();    // Attack → Chase
            orc.PlayerLost();   // Chase → Patrol

            Console.WriteLine("\nСценарий 2: монстр убит во время атаки");
            orc.PlayerSpotted();
            orc.PlayerClose();
            orc.Killed();       // → Dead
            orc.Tick();         // мёртв — ничего не делает
            orc.PlayerClose();  // мёртв — ничего не делает

            Console.WriteLine($"\n  Итоговое состояние [{orc.Name}]: {orc.CurrentState}");
        }
    }
}
