using Task3_Decorator.Domain;

namespace Task3_Decorator.Infrastructure
{
    public class Whip : CondimentDecorator
    {
        public Whip(Application.Beverage b) : base(b) { }
        public override string GetDescription() => beverage.GetDescription() + ", Whip";
        public override double Cost()
        {
            double whipCost = size switch
            {
                CupSize.Small  => 0.08,
                CupSize.Medium => 0.13,
                CupSize.Large  => 0.18,
                _ => 0.13
            };
            return whipCost + beverage.Cost();
        }
    }
}
