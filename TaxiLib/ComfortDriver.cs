namespace TaxiLib
{
    public class ComfortDriver : Driver
    {
        public override string GetName()
        {
            return "Олег";
        }

        public override void Greet()
        {
            Console.WriteLine("Водій: Доброго дня! Чи комфортна для вас температура?");
        }
    }
}
