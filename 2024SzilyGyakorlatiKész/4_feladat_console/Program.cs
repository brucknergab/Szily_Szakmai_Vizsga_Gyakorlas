using System;
using System.IO;
using System.Threading;

namespace GameOfLife
{
    // --- MODELL: Adatstruktúrák és játék logika ---
    
    public interface IPalya
    {
        int Sorok { get; }
        int Oszlopok { get; }
        bool[,] Jatekter { get; }
        void KiszamolKovetkezoAllapot();
    }

    public class EletJatekModell : IPalya
    {
        public int Sorok { get; private set; }
        public int Oszlopok { get; private set; }
        public bool[,] Jatekter { get; private set; }

        public EletJatekModell(string[] kezdoAllapot)
        {
            Sorok = kezdoAllapot.Length;
            Oszlopok = kezdoAllapot[0].Length;
            Jatekter = new bool[Sorok, Oszlopok];

            for (int i = 0; i < Sorok; i++)
            {
                for (int j = 0; j < Oszlopok; j++)
                {
                    Jatekter[i, j] = kezdoAllapot[i][j] == '#';
                }
            }
        }

        public void KiszamolKovetkezoAllapot()
        {
            bool[,] kovetkezoJatekter = new bool[Sorok, Oszlopok];

            for (int r = 0; r < Sorok; r++)
            {
                for (int c = 0; c < Oszlopok; c++)
                {
                    int eloSzomszedok = MegszamolEloSzomszedokat(r, c);

                    if (Jatekter[r, c])
                    {
                        // Sejt túléli, ha 2 vagy 3 szomszédja van
                        kovetkezoJatekter[r, c] = (eloSzomszedok == 2 || eloSzomszedok == 3);
                    }
                    else
                    {
                        // Új sejt születik, ha pontosan 3 szomszédja van
                        kovetkezoJatekter[r, c] = (eloSzomszedok == 3);
                    }
                }
            }

            Jatekter = kovetkezoJatekter;
        }

        private int MegszamolEloSzomszedokat(int sor, int oszlop)
        {
            int szomszedDb = 0;

            for (int dr = -1; dr <= 1; dr++)
            {
                for (int dc = -1; dc <= 1; dc++)
                {
                    if (dr == 0 && dc == 0) continue; // Önmaga nem szomszéd

                    // Ciklikus pálya számítása (ha kimegy a szélén, átjön a másikon)
                    int szomszedSor = (sor + dr + Sorok) % Sorok;
                    int szomszedOszlop = (oszlop + dc + Oszlopok) % Oszlopok;

                    if (Jatekter[szomszedSor, szomszedOszlop])
                    {
                        szomszedDb++;
                    }
                }
            }

            return szomszedDb;
        }
    }

    // --- NÉZET: Megjelenítés ---

    public class JatekKijelzo
    {
        public void Kirajzol(IPalya palya)
        {
            Console.Clear();
            Console.WriteLine("=== ÉLETJÁTÉK (GAME OF LIFE) ===");
            Console.WriteLine("Lépes: <SPACE> | Kilépés: <ESC>\n");

            for (int r = 0; r < palya.Sorok; r++)
            {
                for (int c = 0; c < palya.Oszlopok; c++)
                {
                    Console.Write(palya.Jatekter[r, c] ? "#" : ".");
                }
                Console.WriteLine();
            }
        }
    }

    // --- VEZÉRLŐ: Interakció és folyamat ---

    public class JatekVezerlo
    {
        private readonly IPalya modell;
        private readonly JatekKijelzo nezet;

        public JatekVezerlo(IPalya modell, JatekKijelzo nezet)
        {
            this.modell = modell;
            this.nezet = nezet;
        }

        public void Start()
        {
            nezet.Kirajzol(modell);

            while (true)
            {
                var gomb = Console.ReadKey(intercept: true).Key;

                if (gomb == ConsoleKey.Escape)
                {
                    Console.WriteLine("\nKilépés...");
                    break;
                }
                else if (gomb == ConsoleKey.Spacebar)
                {
                    modell.KiszamolKovetkezoAllapot();
                    nezet.Kirajzol(modell);
                }
            }
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            // Kezdőállapot beállítása (pl 10x20-as mátrix)
            string[] kezdoPalyaminta = {
                "....................",
                "....................",
                ".......#............",
                ".....#.#............",
                "......##............",
                "....................",
                "....................",
                "..........###.......",
                "..........#.........",
                "...........#........"
            };

            // MVC inicializálása
            IPalya modell = new EletJatekModell(kezdoPalyaminta);
            JatekKijelzo nezet = new JatekKijelzo();
            JatekVezerlo vezerlo = new JatekVezerlo(modell, nezet);

            // Játék indítása
            vezerlo.Start();
        }
    }
}
