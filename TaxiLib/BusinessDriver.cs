namespace TaxiLib
{
    public class BusinessDriver : Driver
    {
        public override string GetName()
        {
            return "Віктор";
        }

        public override void Greet()
        {
            Console.WriteLine("Водій: Вітаю! Дозвольте допомогти з багажем.");
        }
    }
}
