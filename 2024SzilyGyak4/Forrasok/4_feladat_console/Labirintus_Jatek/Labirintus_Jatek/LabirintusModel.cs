using System;
using System.Collections.Generic;
using System.Text;

namespace Labirintus_Jatek
{
    public class LabirintusModel
    {
        public char[,] Racs { get; set; }
        public int Magassag { get; set; }
        public int Szelesseg { get; set; }
        public Jatekos Jatekos1 { get; set; }
        public bool JatekFut { get; set; } = true;
        public bool Nyert {  get; set; } = false;
        public DateTime KezdetiIdo {  get; set; } = DateTime.Now;

        public LabirintusModel(string fajlnev)
        {
            Jatekos1 = new Jatekos();
            Beolvasas(fajlnev);
        }

        public void MozgasFolyamatok()
        {
            ConsoleKeyInfo gomb = Console.ReadKey(true);

            Jatekos1.UjY = Jatekos1.Y;
            Jatekos1.UjX = Jatekos1.X;

            switch (gomb.Key)
            {
                case ConsoleKey.W: Jatekos1.UjY--; break;
                case ConsoleKey.S: Jatekos1.UjY++; break;
                case ConsoleKey.A: Jatekos1.UjX--; break;
                case ConsoleKey.D: Jatekos1.UjX++; break;
                case ConsoleKey.Escape: JatekFut = false; break;
                case ConsoleKey.R:
                    Racs[Jatekos1.Y, Jatekos1.X] = ' ';
                    Racs[Jatekos1.kezdoY, Jatekos1.kezdoX] = '*';
                    
                    Jatekos1.X = Jatekos1.kezdoX;
                    Jatekos1.Y = Jatekos1.kezdoY;
                    Jatekos1.UjX = Jatekos1.kezdoX;
                    Jatekos1.UjY = Jatekos1.kezdoY;
                    
                    KezdetiIdo = DateTime.Now;
                    return; // Fontos: visszatérünk, hogy ne fusson le a mozgás ellenőrzés
            }

            try
            {
                if (Racs[Jatekos1.UjY, Jatekos1.UjX] != 'X')
                {
                    Racs[Jatekos1.UjY, Jatekos1.UjX] = '*';
                    Racs[Jatekos1.Y, Jatekos1.X] = ' ';

                    Jatekos1.Y = Jatekos1.UjY;
                    Jatekos1.X = Jatekos1.UjX;

                }
            }
            catch (IndexOutOfRangeException)
            {
                Console.WriteLine("\nA pályáról nem lehet kimenni.");
                Thread.Sleep(1500);
            }

            if (Jatekos1.Y >= Magassag - 1)
            {
                Nyert = true;
                JatekFut = false;
            }

        }





        public void Beolvasas(string fajlnev)
        {
            string[] sorok = File.ReadAllLines(fajlnev);

            Magassag = sorok.Length;
            Szelesseg = sorok[0].Length;

            Racs = new char[Magassag, Szelesseg];

            for (int y = 0; y < Magassag; y++)
            {
                for (int x = 0; x < Szelesseg; x++)
                {
                    Racs[y, x] = sorok[y][x];

                    if (Racs[y, x] == '*')
                    {
                        Jatekos1.Y = y;
                        Jatekos1.X = x;

                        Jatekos1.kezdoX = x;
                        Jatekos1.kezdoY = y;

                    }
                }
            }
        }


    }
}