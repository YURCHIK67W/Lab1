namespace TaxiLib
{
    public class EconomyDriver : Driver
    {
        public override string GetName()
        {
            return "Андрій";
        }

        public override void Greet()
        {
            Console.WriteLine("Водій: Доброго дня! Поїхали.");
        }
    }
}
