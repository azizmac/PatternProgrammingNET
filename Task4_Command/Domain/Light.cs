using System;

namespace Task4_Command.Domain
{
    public class Light
    {
        string _name;
        public Light(string name) { _name = name; }
        public void On()  => Console.WriteLine($"  {_name}: свет включён");
        public void Off() => Console.WriteLine($"  {_name}: свет выключен");
    }
}
