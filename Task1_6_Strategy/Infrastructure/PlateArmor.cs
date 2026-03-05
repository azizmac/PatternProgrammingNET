using System;
using Task1_Strategy.Application;

namespace Task1_Strategy.Infrastructure
{
    public class PlateArmor : IArmor
    {
        public string Name => "Латные доспехи";

        // Хорошо против физического, плохо против магии
        public double GetDefenseAgainst(IWeapon weapon)
        {
            return weapon is MagicStaff ? 0.2 : 0.7;
        }

        public void ShowDefense(IWeapon weapon) =>
            Console.WriteLine($"  {Name}: поглощает {GetDefenseAgainst(weapon) * 100:0}% урона от [{weapon.Name}]");
    }
}
