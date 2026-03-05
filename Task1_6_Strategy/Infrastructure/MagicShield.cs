using System;
using Task1_Strategy.Application;

namespace Task1_Strategy.Infrastructure
{
    public class MagicShield : IArmor
    {
        public string Name => "Магический щит";

        // Отлично против магии
        public double GetDefenseAgainst(IWeapon weapon)
        {
            if (weapon is MagicStaff) return 0.85;
            return 0.25;
        }

        public void ShowDefense(IWeapon weapon) =>
            Console.WriteLine($"  {Name}: поглощает {GetDefenseAgainst(weapon) * 100:0}% урона от [{weapon.Name}]");
    }
}
