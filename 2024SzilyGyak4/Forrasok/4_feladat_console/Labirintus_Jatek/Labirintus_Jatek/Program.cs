namespace Labirintus_Jatek
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string fajlnev = "palya.txt";
            
            LabirintusModel labirintusModel = new LabirintusModel(fajlnev);
            KonzolraVizualizalas konzolraVizualizalas = new KonzolraVizualizalas();

            JatekVezerlo Jatekvezerlo = new JatekVezerlo(labirintusModel, konzolraVizualizalas);

        }
    }
}