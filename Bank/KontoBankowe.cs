using System;

namespace KontoNaMonety
{
    internal class KontoBankowe
    {

        private List<decimal> _historiaWplat = new List<decimal>();
        private decimal _saldo;
        private readonly string _numer;

        private static int _licznikKont = 1;

        public string Numer
        {
            get { return _numer; }
        }
        private decimal _sumaWplat;
        private decimal _najwiekszaWplata;

        public KontoBankowe()
        {
            _numer = $"KB{_licznikKont:D4}";
            _licznikKont++;
        }
        
       

        public void podsumowanie()
        {
            Console.WriteLine($"Numer konta: {_numer}");
            Console.WriteLine($"Saldo: {_saldo} zł");
            Console.WriteLine("Historia wpłat:");
            foreach (var wplata in _historiaWplat)
            {
                Console.WriteLine($"- {wplata} zł");
            }
        }
        public void Wplac(decimal kwota)
        {
            _saldo += kwota;
            _historiaWplat.Add(kwota);
        }
        public bool Wyplac(decimal kwota)
        {
            if (kwota <= 0 || kwota > _saldo)
            {
                Console.WriteLine("Wypłata nieudana. Nieprawidłowa kwota lub brak środków.");
                return false;
            }

            _saldo -= kwota;

            Console.WriteLine($"Wypłacono: {kwota} zł");
            return true;
        }

        public decimal StanKonta()
        {
            return _saldo;
        }

        //public void PokazHistorieWplat()
        //{
        //    for (int i = 0; i < _historiaWplat.Count; i++)
        //    {
        //        Console.WriteLine($"Wpłata {i + 1}: {_historiaWplat[i]} zł");
        //    }

        //}
        public void PokazHistorieWplat()
        {
            if (_historiaWplat.Count == 0)
            {
                Console.WriteLine("Brak wpłat na koncie.");
                Console.WriteLine($"Saldo: {_saldo} zł | Suma wpłat: {_sumaWplat} zł | Największa wpłata: {_najwiekszaWplata} zł");
                return;
            }

            for (int i = 0; i < _historiaWplat.Count; i++)
            {
                Console.WriteLine($"Wpłata {i + 1}: {_historiaWplat[i]} zł");
            }

            Console.WriteLine($"Suma wszystkich wpłat: {SumaWplat()} zł");
            Console.WriteLine($"Aktualne saldo: {_saldo} zł");
            // Saldo różni się od sumy wpłat, ponieważ saldo uwzględnia również wypłaty z bankomatu,
            // natomiast historia wpłat zlicza wyłącznie same wpłaty.
            Console.WriteLine($"Największa wpłata: {NajwiekszaWplata()} zł");
        }
        public decimal SumaWplat()
        {
            decimal suma = 0;
            foreach (decimal wplata in _historiaWplat)
            {
                suma += wplata;
            }
            return suma;
        }

        public decimal NajwiekszaWplata()
        {
            if (_historiaWplat.Count == 0)
            {
                return 0;
            }

            decimal max = _historiaWplat[0];
            foreach (decimal wplata in _historiaWplat)
            {
                if (wplata > max)
                {
                    max = wplata;
                }
            }
            return max;
        }


    }
}