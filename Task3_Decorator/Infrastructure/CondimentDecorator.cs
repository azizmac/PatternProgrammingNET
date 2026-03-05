using Task3_Decorator.Application;

namespace Task3_Decorator.Infrastructure
{
    public abstract class CondimentDecorator : Beverage
    {
        protected Beverage beverage;
        protected CondimentDecorator(Beverage b) { beverage = b; size = b.GetSize(); }
        public override string GetDescription() => beverage.GetDescription();
    }
}
