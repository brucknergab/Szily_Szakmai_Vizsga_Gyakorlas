using System;
using System.Collections.Generic;
using System.Text;

namespace bortonlazadas
{

    public class BortonVezerlo
    {
        private KonzolraIratas konzolraIratas;
        public BortonVezerlo(string Fajlnev, KonzolraIratas KonzolraIratas)
        {
            konzolraIratas = KonzolraIratas;
            Beolvasas(Fajlnev);
        }

        public List<Rab> Rabok = new List<Rab>();
        public char[,] Borton { get; set; }
        public int Magassag, Szelesseg;
        public Jatekos BortonOr = new Jatekos();
        public Kijarat Kapu = new Kijarat();
        public bool Vege = false;
        public bool RabNyert = false;
        public bool JatekosNyert = false;


        public void MindenFuttatasa()
        {
            konzolraIratas.KonzolraRajz(this);
            BortonKitores();
        }


        public void BortonKitores()
        {
            while (Vege == false)
            {
                //Rabok lépései

                foreach (Rab csikosRuhas in Rabok)
                {
                    Random rnd = new Random();

                    if (csikosRuhas.Elfogva == false)
                    {
                        csikosRuhas.LepesY = csikosRuhas.Y;
                        csikosRuhas.LepesX = csikosRuhas.X;

                        int irany = rnd.Next(4);
                        if (irany == 1 && csikosRuhas.LepesY + 1 < Magassag && Borton[csikosRuhas.LepesY + 1, csikosRuhas.LepesX] != 'X')
                        {
                            csikosRuhas.LepesY++;
                        }
                        else if (irany == 2 && csikosRuhas.LepesX + 1 < Szelesseg && Borton[csikosRuhas.LepesY, csikosRuhas.LepesX + 1] != 'X')
                        {
                            csikosRuhas.LepesX++;
                        }
                        else if (irany == 3 && csikosRuhas.LepesX - 1 >= 0 && Borton[csikosRuhas.LepesY, csikosRuhas.LepesX - 1] != 'X')
                        {
                            csikosRuhas.LepesX--;
                        }
                        else if (irany == 0 && csikosRuhas.LepesY - 1 >= 0 && Borton[csikosRuhas.LepesY - 1, csikosRuhas.LepesX] != 'X')
                        {
                            csikosRuhas.LepesY--;
                        }



                        if (csikosRuhas.LepesY != csikosRuhas.Y || csikosRuhas.LepesX != csikosRuhas.X)
                        {
                            Borton[csikosRuhas.LepesY, csikosRuhas.LepesX] = '*';
                            Borton[csikosRuhas.Y, csikosRuhas.X] = ' ';
                        }


                        csikosRuhas.Y = csikosRuhas.LepesY;
                        csikosRuhas.X = csikosRuhas.LepesX;

                        if (csikosRuhas.Y == BortonOr.Y && csikosRuhas.X == BortonOr.X)
                        {
                            csikosRuhas.Elfogva = true;
                        }
                        else if (csikosRuhas.Y == Kapu.Y && csikosRuhas.X == Kapu.X)
                        {
                            RabNyert = true;
                            Vege = true;
                        }
                    }

                    if (Rabok.FindAll(r => r.Elfogva == true).Count() == Rabok.Count())
                    {
                        JatekosNyert = true;
                        Vege = true;
                    }

                }
                //BörtönŐr lépése
                BortonOr.LepesY = BortonOr.Y;
                BortonOr.LepesX = BortonOr.X;

                ConsoleKeyInfo gomb = Console.ReadKey(true);

                switch (gomb.Key)
                {
                    case ConsoleKey.W: if (BortonOr.LepesY > 0) BortonOr.LepesY--; break;
                    case ConsoleKey.S: if (BortonOr.LepesY < Magassag - 1) BortonOr.LepesY++; break;
                    case ConsoleKey.A: if (BortonOr.LepesX > 0) BortonOr.LepesX--; break;
                    case ConsoleKey.D: if (BortonOr.LepesX < Szelesseg - 1) BortonOr.LepesX++; break;
                    case ConsoleKey.Escape: Vege = true; return;
                }

                if (Borton[BortonOr.LepesY, BortonOr.LepesX] != 'X')
                {
                    Borton[BortonOr.LepesY, BortonOr.LepesX] = 'O';
                    Borton[BortonOr.Y, BortonOr.X] = ' ';

                    BortonOr.Y = BortonOr.LepesY;
                    BortonOr.X = BortonOr.LepesX;
                }

                konzolraIratas.KonzolraRajz(this);

            }
        }
        public void Beolvasas(string fajlnev)
        {
            string[] sorok = File.ReadAllLines(fajlnev);

            Magassag = sorok.Length;
            Szelesseg = sorok[0].Length;

            Borton = new char[Magassag, Szelesseg];

            for (int y = 0; y < Magassag; y++)
            {
                for (int x = 0; x < Szelesseg; x++)
                {
                    Borton[y, x] = sorok[y][x];

                    if (Borton[y, x] == '*')
                    {
                        Rabok.Add(new Rab
                        {
                            Y = y,
                            X = x    
                        });
                    }
                    else if (Borton[y, x] == 'O')
                    {
                        BortonOr.Y = y;
                        BortonOr.X = x;
                    }
                    else if (Borton[y, x] == 'T')
                    {
                        Kapu.Y = y;
                        Kapu.X = x;
                    }

                }

            }
        }
    }
}