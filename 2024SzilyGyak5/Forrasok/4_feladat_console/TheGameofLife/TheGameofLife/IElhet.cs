using System;
using System.Collections.Generic;
using System.Text;

namespace TheGameofLife
{
    public interface IElhet
    {
        public bool Halott { get; set; }
        public int Y {  get; set; }
        public int X { get; set; }
    }
}