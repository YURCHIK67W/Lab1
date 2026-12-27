namespace TaxiLib
{
    public class BusinessTariff : Tariff
    {
        public override string GetName()
        {
            return "Бізнес";
        }

        public override int CalculatePrice(int distance)
        {
            return 120 + 30 * distance;
        }
    }
}
