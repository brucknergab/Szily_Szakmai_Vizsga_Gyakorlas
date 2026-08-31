using System;
using System.Collections.Generic;
using System.Text;

namespace bortonlazadas
{
    public class Rab : Karakter, IElet
    {
        public override int Y { get; set; }
        public override int X { get; set; }
        public override int LepesY { get; set; }
        public override int LepesX { get; set; }
        public bool Elfogva { get; set; } = false;
    }
}