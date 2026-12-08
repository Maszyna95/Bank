using System;
using System.Collections.Generic;
using System.Text;

namespace Bank
{
    internal abstract class Automat 
    {
        private readonly decimal[] _przyjmowaneMonety = new decimal[6];

        protected abstract string Nazwa { get; }

        private int[] _iloscMonet;

    }
}
