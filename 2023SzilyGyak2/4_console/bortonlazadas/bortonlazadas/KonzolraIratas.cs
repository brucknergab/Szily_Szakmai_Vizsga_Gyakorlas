using System;
using System.Collections.Generic;
using System.Text;

namespace bortonlazadas
{
    public class KonzolraIratas()
    {
       public void KonzolraRajz(BortonVezerlo vezerlo)
       {
            Console.Clear();
            Console.WriteLine("----- BörtönLázadás Játék -----");
            Console.WriteLine("Kapd el a rabokat! (*), Irányítás - WASD, Kilépés - Esc");
            Console.WriteLine($"Elkapott rabok: {vezerlo.Rabok.FindAll(r => r.Elfogva).Count()}/{vezerlo.Rabok.Count()}\n");

            for (int y = 0; y < vezerlo.Magassag; y++)
            {
                for (int x = 0; x < vezerlo.Szelesseg; x++)
                {
                    Console.Write(vezerlo.Borton[y, x]);
                }
                Console.WriteLine();
            }


            if (vezerlo.Vege == true)
            {
                Console.WriteLine("\nJáték vége!");
                if (vezerlo.JatekosNyert == true)
                {
                    Console.WriteLine("A játékos nyert!");
                }
                else if (vezerlo.RabNyert == true)
                {
                    Console.WriteLine("A Rabok nyertek! Legalább egy meglépett...");
                }
            }

        }

    }
}