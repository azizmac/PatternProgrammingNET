using Task3_Decorator.Application;
using Task3_Decorator.Domain;

namespace Task3_Decorator.Infrastructure
{
    public class DarkRoast : Beverage
    {
        public DarkRoast() { description = "Dark Roast coffee"; }
        public override double Cost() => size switch
        {
            CupSize.Small  => 1.09,
            CupSize.Medium => 1.39,
            CupSize.Large  => 1.79,
            _ => 1.39
        };
    }
}
