using System;
using System.Collections.Generic;
using System.Text;

namespace Labirintus_Jatek
{
    public class KonzolraVizualizalas
    {
        public KonzolraVizualizalas()
        {

        }

        public void KonzolraKiiras(LabirintusModel labirintusModel)
        {
            Console.Clear();
            Console.WriteLine("----- Labirintus Játék -----");
            Console.WriteLine($"Idő: {DateTime.Now - labirintusModel.KezdetiIdo}");
            Console.WriteLine("Irányítás: WASD, Újrakezdés - R, Kilépés - Esc\n");
            PalyaKiiras(labirintusModel);

        }

        public void PalyaKiiras(LabirintusModel labirintusModel)
        {
            for (int y = 0; y < labirintusModel.Magassag; y++)
            {
                for (int x = 0; x < labirintusModel.Szelesseg; x++)
                {
                    Console.Write(labirintusModel.Racs[y, x]);
                }
                Console.WriteLine();
            }
        }

    }
}