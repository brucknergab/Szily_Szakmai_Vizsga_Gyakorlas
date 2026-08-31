namespace _5_feladat_wpf
{
    public class Dal
    {
        public string Eloado { get; set; }
        public string Cim { get; set; }
        public string Mufaj { get; set; }
        public int HosszMasodpercben { get; set; }

        public string Megjelenites => $"{Eloado} - {Cim} ({HosszMasodpercben} mp)";
    }
}
