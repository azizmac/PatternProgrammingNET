using Task3_Decorator.Domain;

namespace Task3_Decorator.Application
{
    public abstract class Beverage
    {
        protected string description = "Unknown Beverage";
        protected CupSize size = CupSize.Medium;

        public virtual string GetDescription() => description;
        public CupSize GetSize() => size;
        public void SetSize(CupSize s) => size = s;
        public abstract double Cost();

        public string SizeName() => size switch
        {
            CupSize.Small  => "S (маленькая)",
            CupSize.Medium => "M (средняя)",
            CupSize.Large  => "L (большая)",
            _ => "?"
        };
    }
}
