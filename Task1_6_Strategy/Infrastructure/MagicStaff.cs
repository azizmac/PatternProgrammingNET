using System;
using Task1_Strategy.Application;

namespace Task1_Strategy.Infrastructure
{
    public class MagicStaff : IWeapon
    {
        public string Name => "Магический посох";
        public int AttackPower => 50;
        public double GetDamageMultiplier() => 1.5;
        public void Attack() => Console.WriteLine($"  Колдует заклинание! (урон: {AttackPower})");
    }
}
