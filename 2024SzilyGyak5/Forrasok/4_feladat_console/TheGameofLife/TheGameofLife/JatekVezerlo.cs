using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace TheGameofLife
{
    public class JatekVezerlo
    {
        private KonzolraIras _konzolraIras;
        private string _fajlHelye;
        public JatekVezerlo(KonzolraIras konzolraIras, string fajlhelye)
        {
            _konzolraIras = konzolraIras;
            _fajlHelye = fajlhelye;

            FajlBeolvasas(fajlhelye);
            ZajlikAzElet();
        }

        public int Magassag { get; set; }
        public int Szelesseg {  get; set; }
        public char[,] Eletter { get; set; }
        public List<Sejt> SejtekListaja = new List<Sejt>();
        public List<Sejt> IdeiglenesSejtekListaja = new List<Sejt>();
        public List<Sejt> HalottakListaja = new List<Sejt>();
        public void FajlBeolvasas(string FajlHelye)
        {
            string[] sorok = File.ReadAllLines(FajlHelye);

            Magassag = sorok.Length;
            Szelesseg = sorok[0].Length;

            Eletter = new char[Magassag, Szelesseg];

            for (int y = 0; y < Magassag; y++)
            {
                for (int x = 0; x < Szelesseg; x++)
                {
                    Eletter[y, x] = sorok[y][x];
                    if (Eletter[y, x] == '#')
                    {
                        SejtekListaja.Add(new Sejt
                        {
                            Halott = false,
                            Y = y,
                            X = x
                        });
                    }
                }
            }


        }


        public void SejtSzomszedok(Sejt sejt)
        {
            List<char> szomszedok = new List<char>();
            int sejtecske = 0;

            // Végigmegyünk a sejt körüli 3x3-as területen
            for (int i = -1; i <= 1; i++)
            {
                for (int j = -1; j <= 1; j++)
                {
                    // Ne vizsgálja saját magát a középpontban
                    if (i == 0 && j == 0) continue;

                    int vizsgaltY = sejt.Y + i;
                    int vizsgaltX = sejt.X + j;

                    // Ellenőrizzük, hogy a szomszédos mező a pálya határain belül van-e
                    if (vizsgaltY >= 0 && vizsgaltY < Magassag && vizsgaltX >= 0 && vizsgaltX < Szelesseg)
                    {
                        szomszedok.Add(Eletter[vizsgaltY, vizsgaltX]);
                    }
                }
            }

            foreach (var szomszed in szomszedok)
            {
                if (szomszed == '#')
                {
                    sejtecske++;
                }
            }

            if (sejtecske > 3 || sejtecske < 2)
            {
                sejt.Halott = true;
            }
            else if (sejtecske == 2)
            {
                IdeiglenesSejtekListaja.Add(sejt.Szaporodas());
            }



        }

        private void HalottakSzamlalasa()
        {
            foreach (var sejtecske in SejtekListaja)
            {
                if (sejtecske.Halott == true)
                {
                    HalottakListaja.Add(sejtecske);
                }
            }
        }

        private void HalottakEltavolitasa()
        {
            SejtekListaja.AddRange(IdeiglenesSejtekListaja);
            SejtekListaja.RemoveAll(sejt => sejt.Halott == true);
        }



        public void ZajlikAzElet()
        {
            bool megyAzElet = true;

            // Kezdeti állapot kirajzolása
            _konzolraIras.KonzolraRajz(this);

            while (megyAzElet)
            {
                // A gombbekérést a while cikluson belülre kell tenni, különben végtelen ciklusba kerül!
                ConsoleKeyInfo gomb = Console.ReadKey(true);

                if (gomb.Key == ConsoleKey.Escape)
                {
                    megyAzElet = false;
                    continue; // Kilépés
                }
                else if (gomb.Key == ConsoleKey.Spacebar)
                {
                    // Space-re léptetjük a játékot

                    // A ToList() létrehoz egy másolatot a listáról, így miközben ezen megyünk végig,
                    // nyugodtan lehet az EREDETI SejtekListaja-hoz hozzáadni (SejtSzomszedok-ban).
                    foreach (Sejt sejt in SejtekListaja.ToList())
                    {
                        SejtSzomszedok(sejt);
                    }

                    // A takarítást és a rajzolást NEM minden egyes sejtnél kell lefuttatni,
                    // hanem csak EGYSZER, miután minden sejtet frissítettünk a körben.
                    HalottakSzamlalasa();
                    HalottakEltavolitasa();

                    // Frissítjük a karakteres mátrixot a módosult sejt lista alapján!
                    FrissitEletter();

                    _konzolraIras.KonzolraRajz(this);
                }
            }
        }

        private void FrissitEletter()
        {
            // Pálya törlése (szóközökkel)
            for (int y = 0; y < Magassag; y++)
            {
                for (int x = 0; x < Szelesseg; x++)
                {
                    Eletter[y, x] = ' ';
                }
            }

            // Élő sejtek rárajzolása
            foreach (var sejt in SejtekListaja)
            {
                if (!sejt.Halott)
                {
                    if (sejt.Y >= 0 && sejt.Y < Magassag && sejt.X >= 0 && sejt.X < Szelesseg)
                    {
                        Eletter[sejt.Y, sejt.X] = '#';
                    }
                }
            }
        }



    }
}