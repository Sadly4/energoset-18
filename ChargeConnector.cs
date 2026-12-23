namespace EnergoSet
{
    internal sealed class ChargeConnector
    {
        public string Code { get; }
        public Tariff Tariff { get; }
        public bool IsInService { get; set; }

        public ChargeConnector(string code, Tariff tariff)
        {
            Code = code;
            Tariff = tariff;
        }

        public override string ToString()
        {
            string status = IsInService ? "обслуживание" : "доступна";
            return $"{Code}  ·  {Tariff.Name}  ·  {status}";
        }
    }
}
