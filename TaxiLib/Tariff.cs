namespace TaxiLib
{
    public abstract class Tariff
    {
        public abstract string GetName();
        public abstract int CalculatePrice(int distance);
    }
}
