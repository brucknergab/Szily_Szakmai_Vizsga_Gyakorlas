using System;
using System.Collections.Generic;
using System.Text;

namespace TheGameofLife
{
    public class Sejt : IElhet, ISzaporodhat
    {
        public bool Halott { get; set; }
        public int Y {  get; set; }
        public int X { get; set; }

        public Sejt Szaporodas()
        {
            Random rnd = new Random();

            return new Sejt
            {
                Halott = false,
                X = rnd.Next(1, 3),
                Y = rnd.Next(1, 3)
            };

        }
    }
}