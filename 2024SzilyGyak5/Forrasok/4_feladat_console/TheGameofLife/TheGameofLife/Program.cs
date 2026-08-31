namespace TheGameofLife
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string fajlhely = "palya.txt";

            KonzolraIras konzolraIras = new KonzolraIras();
            JatekVezerlo jatekVezerlo = new JatekVezerlo(konzolraIras, fajlhely);

        }
    }
}