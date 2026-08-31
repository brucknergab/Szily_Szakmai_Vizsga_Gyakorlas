namespace GameboyApi.DAL.Entities
{
    public class Game
    {
        public int Id { get; set; }
        public string Title { get; set; } = null!;
        public string Type { get; set; } = null!;
        public string Description { get; set; } = string.Empty;
        public string ImagineUrl { get; set; } = string.Empty;
    }
}