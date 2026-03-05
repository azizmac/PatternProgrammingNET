using System;
using Task1_Strategy.Application;

namespace Task1_Strategy.Infrastructure
{
    public class LeatherArmor : IArmor
    {
        public string Name => "Кожаная броня";

        public double GetDefenseAgainst(IWeapon weapon)
        {
            if (weapon is Bow) return 0.5;
            if (weapon is MagicStaff) return 0.3;
            return 0.35;
        }

        public void ShowDefense(IWeapon weapon) =>
            Console.WriteLine($"  {Name}: поглощает {GetDefenseAgainst(weapon) * 100:0}% урона от [{weapon.Name}]");
    }
}
