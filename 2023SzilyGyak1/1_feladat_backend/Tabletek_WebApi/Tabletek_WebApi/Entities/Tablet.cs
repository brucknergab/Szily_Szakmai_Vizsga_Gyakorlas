namespace Tabletek_WebApi.Entities
{
    public class Tablet
    {
        public int Id { get; set; }
        public string Kep { get; set; }
        public string Gyarto { get; set; }
        public int Kepmeret {  get; set; }
        public string Operacios_rendszer { get; set; }
        public int Ar { get; set; }
    }
}