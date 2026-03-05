using System;
using Task1_Strategy.Application;
using Task1_Strategy.Domain;
using Task1_Strategy.Infrastructure;

namespace Task1_Strategy
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Паттерн STRATEGY: персонажи, оружие и броня\n");

            var warrior = new Warrior("Илья");
            var archer = new Archer("Миша");
            var mage = new Mage("Рома");

            Console.WriteLine("Начальные характеристики:");
            warrior.Display();
            archer.Display();
            mage.Display();

            Console.WriteLine("\nВоин атакует мага (меч против магического щита)");
            warrior.PerformAttack();
            mage.TakeDamage(warrior.CurrentWeapon);
            mage.SetArmor(new PlateArmor());

            Console.WriteLine("\nМаг атакует воина (посох против лат)");
            mage.PerformAttack();
            warrior.TakeDamage(mage.CurrentWeapon);

            Console.WriteLine("\nВоин меняет оружие в ходе боя (демонстрация Strategy)");
            warrior.SetWeapon(new Axe());
            warrior.PerformAttack();
            archer.TakeDamage(warrior.CurrentWeapon);

            Console.WriteLine("\nФинальные характеристики");
            warrior.Display();
            archer.Display();
            mage.Display();
        }
    }
}

