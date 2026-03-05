// ЗАДАНИЕ 3: Паттерн Decorator — кофе с размерами порций

using System;
using Task3_Decorator.Application;
using Task3_Decorator.Domain;
using Task3_Decorator.Infrastructure;

namespace Task3_Decorator
{
    static class DrinkPrinter
    {
        public static void Print(Beverage b) =>
            Console.WriteLine($"  {b.SizeName()} | {b.GetDescription()} — ${b.Cost():F2}");
    }

    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Паттерн DECORATOR: кофейня с размерами порций\n");

            // Эспрессо малый
            Beverage b1 = new Espresso();
            b1.SetSize(CupSize.Small);
            DrinkPrinter.Print(b1);

            // Espresso + Mocha (средний)
            Beverage b2 = new Espresso();
            b2.SetSize(CupSize.Medium);
            b2 = new Mocha(b2);
            DrinkPrinter.Print(b2);

            // HouseBlend + Soy + Whip + Whip (большой)
            Beverage b3 = new HouseBlend();
            b3.SetSize(CupSize.Large);
            b3 = new Soy(b3);
            b3 = new Whip(b3);
            b3 = new Whip(b3);
            DrinkPrinter.Print(b3);

            // DarkRoast + Mocha + Soy (маленький)
            Beverage b4 = new DarkRoast();
            b4.SetSize(CupSize.Small);
            b4 = new Mocha(b4);
            b4 = new Soy(b4);
            DrinkPrinter.Print(b4);

            Console.WriteLine("\nДемонстрация разницы цен добавки по размеру:");
            Console.WriteLine("  Soy: Small=$0.10, Medium=$0.15, Large=$0.20");
            Console.WriteLine("  Whip: Small=$0.08, Medium=$0.13, Large=$0.18");
            Console.WriteLine("  Mocha: Small=$0.15, Medium=$0.20, Large=$0.25");
        }
    }
}
