using System;
using System.Collections.Generic;
using System.Globalization;

namespace EnergoSet
{
    internal sealed class ChargingController
    {
        internal static readonly CultureInfo Culture = CultureInfo.GetCultureInfo("ru-RU");

        private readonly List<ChargeConnector> connectors = new List<ChargeConnector>
        {
            new ChargeConnector("A1", new Tariff("Type 2", 12m)),
            new ChargeConnector("A2", new Tariff("CCS", 18m)),
            new ChargeConnector("A3", new Tariff("CHAdeMO", 16m))
        };
        private readonly List<string> history = new List<string>();
        private ChargingSession session;

        public IReadOnlyList<ChargeConnector> Connectors => connectors;
        public IReadOnlyList<string> History => history;
        public ChargingSession Session => session;

        public void Connect(ChargeConnector connector)
        {
            if (session != null) throw new InvalidOperationException("Сначала завершите текущий сеанс.");
            if (!connectors.Contains(connector)) throw new InvalidOperationException("Выберите станцию.");
            if (connector.IsInService) throw new InvalidOperationException("Станция на обслуживании. Выберите другую.");
            session = new ChargingSession(connector);
        }

        public void SetEnergy(int energy)
        {
            ChargingSession draft = RequireDraft();
            if (energy < 1 || energy > 100)
                throw new InvalidOperationException("Введите целое число от 1 до 100 кВт·ч.");
            draft.Energy = energy;
        }

        public void RemoveEnergy()
        {
            RequireDraft().Energy = 0;
        }

        public void Cancel()
        {
            RequireDraft();
            session = null;
        }

        public void StartCharging()
        {
            ChargingSession draft = RequireDraft();
            if (draft.Energy == 0) throw new InvalidOperationException("Добавьте объём энергии в заявку.");
            draft.State = SessionState.Charging;
        }

        // A simulated session always has 40 equal steps, including the final tick.
        public bool AdvanceCharge()
        {
            if (session == null || session.State != SessionState.Charging) return false;

            session.Delivered = Math.Min(session.Energy, session.Delivered + session.Energy / 40m);
            if (session.Delivered < session.Energy) return false;

            session.State = SessionState.Complete;
            history.Insert(0, string.Format(Culture, "{0:g}   {1}   {2} кВт·ч   {3:N2} ₽",
                DateTime.Now, session.Connector.Code, session.Energy, session.Total));
            return true;
        }

        public void Disconnect()
        {
            if (session?.State != SessionState.Complete)
                throw new InvalidOperationException("Дождитесь завершения зарядки.");
            session = null;
        }

        public bool ToggleMaintenance(ChargeConnector connector)
        {
            if (!connectors.Contains(connector)) throw new InvalidOperationException("Выберите станцию.");
            if (session?.Connector == connector)
                throw new InvalidOperationException("Станция занята текущим сеансом.");
            connector.IsInService = !connector.IsInService;
            return connector.IsInService;
        }

        private ChargingSession RequireDraft()
        {
            if (session?.State != SessionState.Draft)
                throw new InvalidOperationException("Сначала подключите свободную станцию.");
            return session;
        }
    }
}
