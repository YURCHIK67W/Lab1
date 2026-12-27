namespace TaxiLib
{
    public class ComfortTariff : Tariff
    {
        public override string GetName()
        {
            return "Комфорт";
        }

        public override int CalculatePrice(int distance)
        {
            return 60 + 15 * distance;
        }
    }
}
