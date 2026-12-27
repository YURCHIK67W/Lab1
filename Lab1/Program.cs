using System;
using TaxiLib;

namespace Lab1
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;

            TaxiFactory factory;

            Console.WriteLine("--- СЛУЖБА ТАКСІ ---");
            Console.WriteLine();
            Console.WriteLine("Оберіть клас таксі:");
            Console.WriteLine("1 - Економ");
            Console.WriteLine("2 - Комфорт");
            Console.WriteLine("3 - Бізнес");
            Console.Write("\nВаш вибір: ");

            string? choice = Console.ReadLine();

            switch (choice)
            {
                case "1":
                    factory = new EconomyTaxiFactory();
                    break;

                case "2":
                    factory = new ComfortTaxiFactory();
                    break;

                case "3":
                    factory = new BusinessTaxiFactory();
                    break;

                default:
                    Console.WriteLine("Неправильний вибір");
                    return;
            }

            Console.Write("Введіть відстань у км (ціле число): ");

            if (!int.TryParse(Console.ReadLine(), out int distance) || distance <= 0 || distance > 1000)
            {
                Console.WriteLine("Неправильна відстань (від 1 до 1000 км)");
                return;
            }

            Car car = factory.CreateCar();
            Driver driver = factory.CreateDriver();
            Tariff tariff = factory.CreateTariff();

            Console.WriteLine("\n--- ІНФОРМАЦІЯ ПРО ЗАМОВЛЕННЯ ---");
            Console.WriteLine("Автомобіль: " + car.GetModel());
            Console.WriteLine("Водій: " + driver.GetName());
            Console.WriteLine("Тариф: " + tariff.GetName());
            Console.WriteLine("Вартість: " + tariff.CalculatePrice(distance) + " грн");

            Console.WriteLine("\n--- ПОЇЗДКА ---");
            driver.Greet();
            car.Drive();

            Console.WriteLine("\nПоїздку завершено");
            Console.ReadKey();
        }
    }
}
