namespace bortonlazadas
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string fajlnev = "palya.txt";

            KonzolraIratas konzolrairatas = new KonzolraIratas();
            BortonVezerlo bortonVezerlo = new BortonVezerlo(fajlnev, konzolrairatas);

            bortonVezerlo.MindenFuttatasa();
        }
    }
}
