namespace TaxiLib
{
    public class BusinessCar : Car
    {
        public override string GetModel()
        {
            return "Mercedes-Benz E-Class";
        }

        public override void Drive()
        {
            Console.WriteLine("Business-таксі їде з максимальним комфортом.");
        }
    }
}
