using System;
using System.Collections.Generic;
using System.Text;

namespace bortonlazadas
{
    public abstract class Karakter
    {
        public abstract int Y { get; set; }
        public abstract int X { get; set; }
        public abstract int LepesY { get; set; }
        public abstract int LepesX { get; set; }
    }
}
