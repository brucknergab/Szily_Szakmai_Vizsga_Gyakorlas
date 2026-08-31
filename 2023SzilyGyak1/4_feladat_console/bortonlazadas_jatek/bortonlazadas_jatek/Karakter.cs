using System;
using System.Collections.Generic;
using System.Text;

namespace bortonlazadas_jatek
{
    public abstract class Karakter
    {
        public abstract int X { get; set; }
        public abstract int Y { get; set; }

        public abstract int UjX {  get; set; }
        public abstract int UjY { get; set; }

    }
}