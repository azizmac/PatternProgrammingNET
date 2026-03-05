using System;
using Task1_Strategy.Application;

namespace Task1_Strategy.Domain
{
    public abstract class Character
    {
        public string Name { get; protected set; }
        public int Health { get; protected set; }
        protected IWeapon weapon;
        protected IArmor armor;

        // Для демонстрации в Main удобнее иметь доступ к текущему оружию снаружи
        public IWeapon CurrentWeapon => weapon;

        // Смена оружия в ходе игры
        public void SetWeapon(IWeapon newWeapon)
        {
            weapon = newWeapon;
            Console.WriteLine($"  [{Name}] берёт в руки: {newWeapon.Name}");
        }

        public void SetArmor(IArmor newArmor)
        {
            armor = newArmor;
            Console.WriteLine($"  [{Name}] надевает: {newArmor.Name}");
        }

        public void PerformAttack()
        {
            Console.Write($"  [{Name}] атакует — ");
            weapon.Attack();
        }

        // Задание 6: расчёт урона зависит от брони и оружия атакующего
        public void TakeDamage(IWeapon attackerWeapon)
        {
            int rawDamage = (int)(attackerWeapon.AttackPower * attackerWeapon.GetDamageMultiplier());
            double reduction = armor?.GetDefenseAgainst(attackerWeapon) ?? 0;
            int actualDamage = (int)(rawDamage * (1 - reduction));
            Health -= actualDamage;
            Console.WriteLine($"  [{Name}] получает {actualDamage} урона (сырой: {rawDamage}, броня поглотила {reduction * 100:0}%). HP: {Health}");
        }

        public abstract void Display();
    }
}

