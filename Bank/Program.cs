using Bank;
using KontoNaMonety;
using System;

namespace KontoNaMonety
{
    internal class Program : Automat
    {
        static void Main(string[] args)
        {
            KontoBankowe konto = new KontoBankowe();
            Automat automat = new Automat();
            Bankomat bankomat = new Bankomat();
            KontoBankowe pusteKonto = new KontoBankowe();

            bankomat.ZaladujMonety(2m, 10);
            bankomat.ZaladujMonety(5m, 5);

            Console.WriteLine("Wrzucaj monety.");
            Console.WriteLine("Dozwolone: 5, 2, 1, 0.5, 0.2, 0.1");
            Console.WriteLine("Wpisz 'koniec', aby zakończyć. ");
            Console.WriteLine();

            while (true)
            {
                Console.WriteLine();
                Console.Write("Wybierz Monety do Wplaty (5, 2, 1, 0.5, 0.2, 0.1) lub 'koniec': ");

                string wpis = Console.ReadLine();

                if (wpis.ToLower() == "koniec")
                {
                    Console.WriteLine();
                    break;
                }

                string[] monety = wpis.Split(' ', StringSplitOptions.RemoveEmptyEntries);

                foreach (string moneta in monety)
                {
                    automat.WrzucMonete(konto, moneta);
                }
            }

            automat.PokazMonety();
            Console.WriteLine();
            decimal[] historiaWplat = new decimal[1];
            List<decimal> ListaHistoriWplat = new List<decimal>();
            // Wyświetlenie stanu
            bankomat.ObsluzWyplaty(konto);

            Console.WriteLine("historia wplat:");
            konto.PokazHistorieWplat();
            Console.WriteLine();
            bankomat.PokazStan();
            Console.WriteLine();
            konto.podsumowanie();
            

            
            pusteKonto.PokazHistorieWplat();

            // Ładowanie monet
            //bankomat.ZaladujMonety(5m, 10);
            //bankomat.ZaladujMonety(2m, 10);
            //bankomat.ZaladujMonety(1m, 10);
            //bankomat.ZaladujMonety(0.5m, 10);
            //bankomat.ZaladujMonety(0.2m, 10);
            //bankomat.ZaladujMonety(0.1m, 10);
        }
    }
}