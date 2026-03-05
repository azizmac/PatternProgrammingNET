using System;
using Task1_Strategy.Application;

namespace Task1_Strategy.Infrastructure
{
    public class Bow : IWeapon
    {
        public string Name => "Лук";
        public int AttackPower => 20;
        public double GetDamageMultiplier() => 1.2; // точнее
        public void Attack() => Console.WriteLine($"  Стреляет из лука! (урон: {AttackPower})");
    }
}
