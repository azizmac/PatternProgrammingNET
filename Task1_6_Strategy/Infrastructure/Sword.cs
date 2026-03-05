using System;
using Task1_Strategy.Application;

namespace Task1_Strategy.Infrastructure
{
    public class Sword : IWeapon
    {
        public string Name => "Меч";
        public int AttackPower => 30;
        public double GetDamageMultiplier() => 1.0;
        public void Attack() => Console.WriteLine($"  Рубит мечом! (урон: {AttackPower})");
    }
}
