namespace TaxiLib
{
    public abstract class TaxiFactory
    {
        public abstract Car CreateCar();
        public abstract Driver CreateDriver();
        public abstract Tariff CreateTariff();
    }
}
