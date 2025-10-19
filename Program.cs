using System;
using System.Collections.Generic;

namespace Zadanie02_Pojazdy
{
    class Program
    {
        static void Main()
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8; // UTF-8 dla poprawnego wyświetlania znaków
            List<Cars> vehicles = new List<Cars>(); // lista wszystkich dodanych samochodów

            while (true)
            {
                Console.WriteLine("=== MENU GŁÓWNE ===");
                Console.WriteLine("1. Dodaj nowy pojazd");
                Console.WriteLine("2. Wyświetl wszystkie pojazdy");
                Console.WriteLine("0. Zakończ program");
                Console.Write("Wybierz opcję: ");

                string choice = Console.ReadLine();
                Console.Clear();

                switch (choice)
                {
                    case "1":
                        Cars newCar = new Cars();
                        newCar.Read1();
                        vehicles.Add(newCar);
                        Console.Clear();
                        Console.WriteLine("Pojazd został dodany poprawnie.\n");
                        newCar.Show1();

                        Console.WriteLine("\nNaciśnij dowolny klawisz, aby wrócić do menu...");
                        Console.ReadKey();
                        Console.Clear();
                        break;

                    case "2":
                        if (vehicles.Count == 0)
                        {
                            Console.WriteLine("Brak dodanych pojazdów.\n");
                        }
                        else
                        {
                            Console.WriteLine("=== Lista wszystkich pojazdów ===\n");
                            int counter = 1;
                            foreach (var car in vehicles)
                            {
                                Console.WriteLine($"Pojazd #{counter}:");
                                car.Show1();
                                Console.WriteLine("----------------------------");
                                counter++;
                            }
                        }

                        Console.WriteLine("\nNaciśnij dowolny klawisz, aby wrócić do menu...");
                        Console.ReadKey();
                        Console.Clear();
                        break;

                    case "0":
                        Console.WriteLine("Zamykanie programu...");
                        return;

                    default:
                        Console.WriteLine("Nieprawidłowa opcja. Spróbuj ponownie.\n");
                        break;
                }
            }
        }
    }
}
