using System;

namespace Task1_Strategy.Application
{
    public interface IArmor
    {
        string Name { get; }
        // Задание 6: эффективность защиты зависит от вида оружия атакующего
        double GetDefenseAgainst(IWeapon weapon);
        void ShowDefense(IWeapon weapon);
    }
}
