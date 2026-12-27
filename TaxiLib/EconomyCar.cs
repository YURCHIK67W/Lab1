namespace TaxiLib
{
    public class EconomyCar : Car
    {
        public override string GetModel()
        {
            return "Renault Logan";
        }

        public override void Drive()
        {
            Console.WriteLine("Economy-таксі їде найкоротшим маршрутом.");
        }
    }
}
