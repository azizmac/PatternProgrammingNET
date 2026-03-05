using System;
using Task1_Strategy.Application;
using Task1_Strategy.Infrastructure;

namespace Task1_Strategy.Domain
{
    public class Archer : Character
    {
        public Archer(string name)
        {
            Name = name;
            Health = 100;
            weapon = new Bow();
            armor = new LeatherArmor();
        }

        public override void Display() =>
            Console.WriteLine($"  Лучник [{Name}] | HP:{Health} | Оружие:{weapon.Name} | Броня:{armor?.Name}");
    }
}

