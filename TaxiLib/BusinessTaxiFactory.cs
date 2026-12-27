namespace TaxiLib
{
    public class BusinessTaxiFactory : TaxiFactory
    {
        public override Car CreateCar()
        {
            return new BusinessCar();
        }

        public override Driver CreateDriver()
        {
            return new BusinessDriver();
        }

        public override Tariff CreateTariff()
        {
            return new BusinessTariff();
        }
    }
}
