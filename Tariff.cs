namespace EnergoSet
{
    internal sealed class Tariff
    {
        public string Name { get; }
        public decimal PricePerKwh { get; }

        public Tariff(string name, decimal pricePerKwh)
        {
            Name = name;
            PricePerKwh = pricePerKwh;
        }

        public decimal Calculate(int energy)
        {
            return energy * PricePerKwh;
        }
    }
}
