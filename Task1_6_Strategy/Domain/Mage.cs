using System;
using Task1_Strategy.Application;
using Task1_Strategy.Infrastructure;

namespace Task1_Strategy.Domain
{
    public class Mage : Character
    {
        public Mage(string name)
        {
            Name = name;
            Health = 80;
            weapon = new MagicStaff();
            armor = new MagicShield();
        }

        public override void Display() =>
            Console.WriteLine($"  Маг [{Name}] | HP:{Health} | Оружие:{weapon.Name} | Броня:{armor?.Name}");
    }
}

