using System;
using Task1_Strategy.Application;
using Task1_Strategy.Infrastructure;

namespace Task1_Strategy.Domain
{
    public class Warrior : Character
    {
        public Warrior(string name)
        {
            Name = name;
            Health = 150;
            weapon = new Sword();
            armor = new PlateArmor();
        }

        public override void Display() =>
            Console.WriteLine($"  Воин [{Name}] | HP:{Health} | Оружие:{weapon.Name} | Броня:{armor?.Name}");
    }
}

