namespace bortonlazadas_jatek
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string fajlNev = "palya.txt";
            KonzolraIras konzolraIras = new KonzolraIras();
            JatekVezerlo jatekVezerlo = new JatekVezerlo(konzolraIras, fajlNev);
        }
    }
}
