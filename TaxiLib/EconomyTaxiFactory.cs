namespace TaxiLib
{
    public class EconomyTaxiFactory : TaxiFactory
    {
        public override Car CreateCar()
        {
            return new EconomyCar();
        }

        public override Driver CreateDriver()
        {
            return new EconomyDriver();
        }

        public override Tariff CreateTariff()
        {
            return new EconomyTariff();
        }
    }
}
