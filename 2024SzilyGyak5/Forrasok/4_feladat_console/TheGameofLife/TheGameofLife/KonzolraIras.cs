using System;
using System.Collections.Generic;
using System.Text;

namespace TheGameofLife
{
    public class KonzolraIras
    {

        public void KonzolraRajz(JatekVezerlo jatekVezerlo)
        {
            Console.Clear();
            Console.WriteLine("----- The Game of Life -----");
            Console.WriteLine("Irányítás: Space - következő kör, Esc - Kilépés\n");

            for (int y = 0; y < jatekVezerlo.Magassag; y++)
            {
                for (int x = 0; x < jatekVezerlo.Szelesseg; x++)
                {
                    Console.Write(jatekVezerlo.Eletter[y, x]);
                }
                Console.WriteLine();
            }

        }
    }
}