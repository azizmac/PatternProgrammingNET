using Task3_Decorator.Domain;

namespace Task3_Decorator.Infrastructure
{
    public class Soy : CondimentDecorator
    {
        public Soy(Application.Beverage b) : base(b) { }
        public override string GetDescription() => beverage.GetDescription() + ", Soy";
        public override double Cost()
        {
            double soyCost = size switch
            {
                CupSize.Small  => 0.10,
                CupSize.Medium => 0.15,
                CupSize.Large  => 0.20,
                _ => 0.15
            };
            return soyCost + beverage.Cost();
        }
    }
}
