using System;

namespace Zadanie02_Pojazdy
{
    public class Vehicles
    {
        // Pola wspólne
        protected int id;              // nadawany automatycznie
        protected string name;
        protected string manufacturer;
        protected string model;        // nowy: tekstowy model pojazdu
        protected double mileage;
        protected int years;
        protected string registrationNumber;

        private static int nextId = 1; // generator unikalnych ID

        // Konstruktor nadający automatycznie ID
        public Vehicles()
        {
            id = nextId++;
        }

        // Wczytywanie danych
        public virtual void Read()
        {
            Console.WriteLine($"Numer pojazdu (ID): {id}");

            Console.Write("Podaj nazwę pojazdu: ");
            name = Console.ReadLine();

            Console.Write("Podaj producenta: ");
            manufacturer = Console.ReadLine();

            Console.Write("Podaj model (np. Astra G): ");
            model = Console.ReadLine();

            Console.Write("Podaj przebieg (w km): ");
            mileage = ReadPositiveDouble();

            Console.Write("Podaj datę produkcji: ");
            years = ReadPositiveInt();

            Console.Write("Podaj numer rejestracyjny: ");
            registrationNumber = Console.ReadLine();
        }

        // Wyświetlanie danych
        public virtual void Show()
        {
            Console.WriteLine("\n=== Dane pojazdu ===");
            Console.WriteLine($"ID: {id}");
            Console.WriteLine($"Nazwa: {name}");
            Console.WriteLine($"Producent: {manufacturer}");
            Console.WriteLine($"Model: {model}");
            Console.WriteLine($"Przebieg: {mileage} km");
            Console.WriteLine($"Wiek: {years} lat");
            Console.WriteLine($"Numer rejestracyjny: {registrationNumber}");
        }

        // Pomocnicze metody walidacji
        protected int ReadPositiveInt()
        {
            int value;
            while (!int.TryParse(Console.ReadLine(), out value) || value <= 0)
                Console.Write("Błędna wartość. Wprowadź liczbę dodatnią: ");
            return value;
        }

        protected double ReadPositiveDouble()
        {
            double value;
            while (!double.TryParse(Console.ReadLine(), out value) || value <= 0)
                Console.Write("Błędna wartość. Wprowadź liczbę dodatnią: ");
            return value;
        }
    }
}
