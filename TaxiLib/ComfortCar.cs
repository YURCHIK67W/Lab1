namespace TaxiLib
{
    public class ComfortCar : Car
    {
        public override string GetModel()
        {
            return "Toyota Camry";
        }

        public override void Drive()
        {
            Console.WriteLine("Comfort-таксі їде плавно, увімкнено кондиціонер.");
        }
    }
}
