using System;
using System.Collections.Generic;
using System.Text;

namespace bortonlazadas_jatek
{
    public class JatekVezerlo
    {
        private KonzolraIras _konzolraIras;
        private string _fajlnev;
        public List<Rab> Rabok { get; set; } = new List<Rab>();
        public char[,] Racs { get; set; }
        public int Magassag { get; set; }
        public int Szelesseg { get; set; }
        public bool FutaJatek = true;
        public Jatekos Jatekos1 { get; set; }
        public bool RabNyert = false;
        public bool JatekosNyert = false;
        public JatekVezerlo(KonzolraIras konzolraIras, string fajlNev)
        {
            _konzolraIras = konzolraIras;
            _fajlnev = fajlNev;

            FajlBeolvasas(fajlNev);

            FolyamatbanLevoJatek();

        }


        public void FolyamatbanLevoJatek()
        {
            _konzolraIras.KonzolraRajz(this);

            Jatekos1.UjY = Jatekos1.Y;
            Jatekos1.UjX = Jatekos1.X;

            while (FutaJatek == true)
            {
                ConsoleKeyInfo gomb = Console.ReadKey(true);

                switch (gomb.Key)
                {
                    case ConsoleKey.W: Jatekos1.UjY--; break;
                    case ConsoleKey.S: Jatekos1.UjY++; break;
                    case ConsoleKey.A: Jatekos1.UjX--; break;
                    case ConsoleKey.D: Jatekos1.UjX++; break;
                    case ConsoleKey.Escape: FutaJatek = false; return;
                }

                try
                {
                    if (Racs[Jatekos1.UjY, Jatekos1.UjX] != 'X')
                    {
                        Racs[Jatekos1.UjY, Jatekos1.UjX] = 'O';
                        Racs[Jatekos1.Y, Jatekos1.X] = ' ';


                        Jatekos1.Y = Jatekos1.UjY;
                        Jatekos1.X = Jatekos1.UjX;
                    }
                }
                catch (IndexOutOfRangeException)
                {
                    Console.WriteLine("\n Nem lehet kimenni a börtönből!");
                    Thread.Sleep(1500);
                }


                


                if (Rabok.All(r => r.Halott == true))
                {
                    JatekosNyert = true;
                    FutaJatek = false;
                }

                foreach (Rab rab in Rabok)
                {
                    if (rab.Y == Jatekos1.Y && rab.X == Jatekos1.X)
                    {
                        rab.Halott = true;
                    }

                    if (rab.Halott == true)
                    {
                        continue;
                    }
                    Rab megMozdultRab = Mozog(rab);



                    Racs[rab.Y, rab.X] = ' ';
                    Racs[rab.UjY, rab.UjX] = '*';


                    rab.Y = megMozdultRab.Y;
                    rab.X = megMozdultRab.X;


                    if (Racs[rab.Y, rab.X] == 'T')
                    {
                        RabNyert = true;
                        FutaJatek = false;
                    }
                }

                _konzolraIras.KonzolraRajz(this);


            }
}

        public Rab Mozog(Rab rab)
        {
            Random rnd = new Random();

            if (rnd.Next(1, 2) == 1)
            {
                if (rnd.Next(1, 2) == 1)
                {
                    rab.UjY = rab.Y - 1;
                }
                else
                {
                    rab.UjY = rab.Y + 1;
                }
            }
            else
            {
                if (rnd.Next(1, 2) == 1)
                {
                    rab.UjX = rab.X - 1;
                }
                else
                {
                    rab.UjX = rab.X + 1;
                }
            }

            if (rab.Y + rab.UjY > Magassag - 1 || rab.X + rab.UjX > Szelesseg - 1)
            {

            }
            else
            {
                rab.Y += rab.UjY;
                rab.X += rab.UjX;
            }
            return rab;

        }





        void FajlBeolvasas(string fajlneve)
        {
            string[] sorok = File.ReadAllLines(fajlneve);
            Magassag = sorok.Length;
            Szelesseg = sorok[0].Length;

            Racs = new char[Magassag, Szelesseg];
            Jatekos1 = new Jatekos();

            for (int y = 0; y < Magassag; y++)
            {
                for (int x = 0; x < Szelesseg; x++)
                {
                    Racs[y, x] = sorok[y][x];

                    if (Racs[y, x] == '*')
                    {
                        Rabok.Add(new Rab
                        {
                            Halott = false,
                            Y = y,
                            X = x
                        });
                    }
                    else if (Racs[y, x] == 'O')
                    {
                        Jatekos1.Y = y;
                        Jatekos1.X = x;
                    }

                }
            }

        }



    }
}