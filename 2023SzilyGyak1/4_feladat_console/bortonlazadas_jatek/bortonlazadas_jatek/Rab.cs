using System;
using System.Collections.Generic;
using System.Text;

namespace bortonlazadas_jatek
{
    public class Rab : Karakter, IElet
    {
        public override int X { get; set; }
        public override int Y { get; set; }
        public override int UjX { get; set; }
        public override int UjY { get; set; }
        public bool Halott { get; set; }

    }
}