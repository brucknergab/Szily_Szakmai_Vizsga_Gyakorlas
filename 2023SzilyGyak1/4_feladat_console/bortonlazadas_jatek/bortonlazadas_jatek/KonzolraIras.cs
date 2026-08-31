using System;
using System.Collections.Generic;
using System.Text;

namespace bortonlazadas_jatek
{
    public class KonzolraIras()
    {
        public void KonzolraRajz(JatekVezerlo jatekVezerlo)
        {
            Console.Clear();
            Console.WriteLine("----- Börtönjáték -----");
            Console.WriteLine("Kapd el a Rabokat! Irányítás - WASD, Kilépés: Esc");
            Console.WriteLine($"Elkapott rablók: ({jatekVezerlo.Rabok.FindAll(r => r.Halott == true).Count()}/{jatekVezerlo.Rabok.Count()})\n");

            for (int y = 0; y < jatekVezerlo.Magassag; y++)
            {
                for (int x = 0; x < jatekVezerlo.Szelesseg; x++)
                {
                    Console.Write(jatekVezerlo.Racs[y, x]);
                }
                Console.WriteLine();
            }


        }

    }
}