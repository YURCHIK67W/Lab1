namespace TaxiLib
{
    public class EconomyTariff : Tariff
    {
        public override string GetName()
        {
            return "Економ";
        }

        public override int CalculatePrice(int distance)
        {
            return 40 + 10 * distance;
        }
    }
}
