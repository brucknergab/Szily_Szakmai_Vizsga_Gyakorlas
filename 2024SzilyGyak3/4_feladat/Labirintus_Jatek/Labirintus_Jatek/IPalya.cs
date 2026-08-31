using System;
using System.Collections.Generic;
using System.Text;

namespace Labirintus_Jatek
{
    public interface IPalya
    {
        public int Szelesseg {  get; set; }
        public int Magassag {  get; set; }
        public char[,] Palya {  get; set; }

    }
}