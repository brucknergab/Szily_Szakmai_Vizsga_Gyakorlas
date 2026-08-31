using System;
using System.Collections.Generic;
using System.Text;

namespace Labirintus_Jatek
{
    public class Jatekos : IMozgathato
    {
        public int X { get; set; }
        public int Y { get; set; }
        public int UjX { get; set; }
        public int UjY { get; set; }

        public int kezdoX { get; set; }
        public int kezdoY { get; set; }
    }
}