using System.Security.Cryptography.X509Certificates;

namespace Labirintus_Jatek
{
    internal class Program
    {
        static char[,] palya;
        static int jatekosX, jatekosY;
        static int ujX, ujY;
        static bool jatekFut = true;
        static void Main(string[] args)
        {
            DateTime kezdetIdo = DateTime.Now;
            string[] sorok = File.ReadAllLines("palya.txt");

            palya = new char[sorok.Length , sorok[0].Length];


            for (int y = 0; y < sorok.Length; y++)
            {
                for (int x = 0; x < sorok[0].Length; x++)
                {
                    palya[y, x] = sorok[y][x];

                    if (palya[y, x] == '*')
                    {
                        jatekosY = y;
                        jatekosX = x;
                    }

                }
            }

            
            while (jatekFut)
            {
                Console.Clear();
                Console.WriteLine($"\nEltelt idő: {DateTime.Now - kezdetIdo} mp\n");

                for (int y = 0; y < palya.GetLength(0); y++)
                {
                    for (int x = 0; x < palya.GetLength(1); x++)
                    {
                        Console.Write(palya[y, x]);
                    }
                    Console.WriteLine();
                }
                
                ConsoleKeyInfo gomb = Console.ReadKey(true);

                ujY = jatekosY;
                ujX = jatekosX;

                switch (gomb.Key)
                {
                    case ConsoleKey.W: ujY--; break;
                    case ConsoleKey.S: ujY++; break;
                    case ConsoleKey.A: ujX--; break;
                    case ConsoleKey.D: ujX++; break;
                    case ConsoleKey.Escape: jatekFut = false; break;
                }   
                

                try
                {
                    if (palya[ujY, ujX] != 'X')
                    {
                        palya[jatekosY, jatekosX] = ' ';

                        palya[ujY, ujX] = '*';
                        jatekosY = ujY;
                        jatekosX = ujX;
                    }
                }
                catch (IndexOutOfRangeException ex)
                {
                    Console.WriteLine("\nA határon kívül nem megyünk.");
                    Thread.Sleep(1000);
                }


                if (palya[jatekosY, jatekosX] == palya[16, 19] ||
                    palya[jatekosY, jatekosX] == palya[16, 20] ||
                    palya[jatekosY, jatekosX] == palya[16, 21])
                {
                    jatekFut = false;
                }
            }


            Console.WriteLine("Kijutottál, nyertél!");
            Console.ReadKey();
        }
    }
}