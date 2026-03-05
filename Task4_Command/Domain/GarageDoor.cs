using System;

namespace Task4_Command.Domain
{
    public class GarageDoor
    {
        public void Up()   => Console.WriteLine("  Гаражная дверь: открыта");
        public void Down() => Console.WriteLine("  Гаражная дверь: закрыта");
    }
}
