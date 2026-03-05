using Task3_Decorator.Domain;

namespace Task3_Decorator.Infrastructure
{
    public class Mocha : CondimentDecorator
    {
        public Mocha(Application.Beverage b) : base(b) { }
        public override string GetDescription() => beverage.GetDescription() + ", Mocha";
        public override double Cost()
        {
            double mochaCost = size switch
            {
                CupSize.Small  => 0.15,
                CupSize.Medium => 0.20,
                CupSize.Large  => 0.25,
                _ => 0.20
            };
            return mochaCost + beverage.Cost();
        }
    }
}
