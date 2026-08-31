using System;
using System.Collections.Generic;
using System.Text;

namespace Labirintusjatek
{
    public interface IMozoghat
    {
        public int Y { get; set; }
        public int X { get; set; }
        public int KoviY { get; set; }
        public int KoviX { get; set; }
    }
}