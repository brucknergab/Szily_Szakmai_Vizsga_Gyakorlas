using System.ComponentModel.DataAnnotations;
namespace GameboyApi.Entities
{
    public class Game
    {
        public int Id { get; set; }
        [Required]
        public string Title { get; set; } = null!;
        [Required]
        public string Type { get; set; } = null!;
        public string Description { get; set; } = string.Empty;
        public string ImageUrl { get; set; } = string.Empty;

    }
}