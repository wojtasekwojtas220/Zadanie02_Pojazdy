using System;

namespace Zadanie02_Pojazdy
{
    public class Cars : Vehicles
    {
        private string engine;
        private string color;

        public void Read1()
        {
            base.Read();

            Console.Write("Podaj rodzaj silnika: ");
            engine = Console.ReadLine();

            Console.Write("Podaj kolor samochodu: ");
            color = Console.ReadLine();

        }

        public void Show1()
        {
            base.Show();

            Console.WriteLine($"Silnik: {engine}");
            Console.WriteLine($"Kolor: {color}");
        }
    }
}
