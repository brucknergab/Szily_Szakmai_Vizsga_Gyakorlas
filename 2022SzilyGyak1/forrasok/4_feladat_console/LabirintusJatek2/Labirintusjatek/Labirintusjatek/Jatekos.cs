using System;
using System.Collections.Generic;
using System.Text;

namespace Labirintusjatek
{
    public class Jatekos : IMozoghat
    {
        public int KezdoY {  get; set; }
        public int KezdoX { get; set; }
        public int Y { get; set; }
        public int X { get; set; }
        public int KoviY { get; set; }
        public int KoviX { get; set; }
    }
}