using Task3_Decorator.Application;
using Task3_Decorator.Domain;

namespace Task3_Decorator.Infrastructure
{
    public class HouseBlend : Beverage
    {
        public HouseBlend() { description = "House Blend coffee"; }
        public override double Cost() => size switch
        {
            CupSize.Small  => 0.79,
            CupSize.Medium => 0.99,
            CupSize.Large  => 1.29,
            _ => 0.99
        };
    }
}
