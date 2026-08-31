using System;
using System.Collections.Generic;
using System.Net.Mail;
using System.Text;
using System.IO;

namespace Labirintus_Jatek
{
    public class PalyaClass : IPalya
    {
        static bool JatekFutas = true;
        static bool Nyert = false;
        static DateTime KezdetIdo = DateTime.Now;
        public PalyaClass(string fajlNeve)
        {
            FajlbolOlvas(fajlNeve);
            PalyaKonzolraIras();

            while (JatekFutas)
            {
                MozgasiLogika();
                KonzolraIras();
            }
        }

        public int Szelesseg { get; set; }
        public int Magassag { get; set; }
        public char[,] Palya { get; set; }
        public int JatekosY { get; set; }
        public int JatekosX { get; set; }

        public void FajlbolOlvas(string fajlNeve)
        {

            string[] sorok = File.ReadAllLines(fajlNeve);

            Magassag = sorok.Length;
            Szelesseg = sorok[0].Length;
            
            Palya = new char[Magassag, Szelesseg];

            for (int y = 0; y < Magassag; y++)
            {
                for (int x = 0; x < Szelesseg; x++)
                {
                    Palya[y, x] = sorok[y][x];

                    if (Palya[y, x] == '*')
                    {
                        JatekosY = y;
                        JatekosX = x;
                    }

                }
            }
        }

        public void MozgasiLogika()
        {
            int ujY = JatekosY;
            int ujX = JatekosX;
            ConsoleKeyInfo gomb = Console.ReadKey(true);

            switch (gomb.Key)
            {
                case ConsoleKey.W: ujY--; break;
                case ConsoleKey.S: ujY++; break;
                case ConsoleKey.A: ujX--; break;
                case ConsoleKey.D: ujX++; break;
                case ConsoleKey.Escape: JatekFutas = false; break;
            }

            try
            {
                if (Palya[ujY, ujX] != 'X')
                {
                    Palya[ujY, ujX] = '*';
                    Palya[JatekosY, JatekosX] = ' ';

                    JatekosY = ujY;
                    JatekosX = ujX;


                    if (JatekosY >= Magassag - 1)
                    {
                        Nyert = true;
                        JatekFutas = false;
                    }

                }
            }
            catch (IndexOutOfRangeException)
            {
                Console.WriteLine("\nA pálya határán kívül nem lehet menni!\n");
                Thread.Sleep(2000);
            }
        }

        public void KonzolraIras()
        {
            PalyaKonzolraIras();

            if (JatekFutas == false)
            {
                Console.WriteLine("\nJáték vége!");
                if (Nyert == true)
                {
                    Console.WriteLine("Kijutott, Nyert!");
                }
                else
                {
                    Console.WriteLine("Kilépett");
                }
                Console.ReadKey();
            }

        }

        public void PalyaKonzolraIras()
        {
            Console.Clear();
            Console.WriteLine("---- Labirintus játék ----\n");
            Console.WriteLine("Mozgás: W A S D, Escape - Kilépés");
            Console.WriteLine($"Eltelt idő: {DateTime.Now - KezdetIdo} mp\n");

            for (int y = 0; y < Magassag; y++)
            {
                for (int x = 0; x < Szelesseg; x++)
                {
                    Console.Write(Palya[y, x]);
                }
                Console.WriteLine();
            }
        }
        
    }
}