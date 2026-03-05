using System;

namespace Task1_Strategy.Application
{
    public interface IWeapon
    {
        string Name { get; }
        int AttackPower { get; }
        void Attack();
        double GetDamageMultiplier();
    }
}
