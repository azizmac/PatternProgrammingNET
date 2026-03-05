using System;
using Task1_Strategy.Application;

namespace Task1_Strategy.Infrastructure
{
    public class Axe : IWeapon
    {
        public string Name => "Топор";
        public int AttackPower => 40;
        public double GetDamageMultiplier() => 0.9; // медленный
        public void Attack() => Console.WriteLine($"  Рубит топором! (урон: {AttackPower})");
    }
}
