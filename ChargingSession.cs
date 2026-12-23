namespace EnergoSet
{
    internal enum SessionState { Draft, Charging, Complete }

    internal sealed class ChargingSession
    {
        public ChargeConnector Connector { get; }
        public int Energy { get; set; }
        public decimal Delivered { get; set; }
        public SessionState State { get; set; }
        public decimal Total => Connector.Tariff.Calculate(Energy);
        public int Percent => Energy == 0 ? 0 : (int)(Delivered * 100 / Energy);

        public ChargingSession(ChargeConnector connector)
        {
            Connector = connector;
        }
    }
}
