namespace TaxiLib
{
    public class ComfortTaxiFactory : TaxiFactory
    {
        public override Car CreateCar()
        {
            return new ComfortCar();
        }

        public override Driver CreateDriver()
        {
            return new ComfortDriver();
        }

        public override Tariff CreateTariff()
        {
            return new ComfortTariff();
        }
    }
}
