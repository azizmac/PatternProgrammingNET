using Task3_Decorator.Application;
using Task3_Decorator.Domain;

namespace Task3_Decorator.Infrastructure
{
    public class Espresso : Beverage
    {
        public Espresso() { description = "Espresso"; }
        public override double Cost() => size switch
        {
            CupSize.Small  => 1.49,
            CupSize.Medium => 1.99,
            CupSize.Large  => 2.49,
            _ => 1.99
        };
    }
}
