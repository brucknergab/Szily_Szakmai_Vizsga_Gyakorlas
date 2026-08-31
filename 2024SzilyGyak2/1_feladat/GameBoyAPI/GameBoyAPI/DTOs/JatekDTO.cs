using System.ComponentModel.DataAnnotations;

namespace GameBoyAPI.DTOs
{
    public class JatekDTO
    {
        [Required]
        public int id { get; set; }
        [Required]
        public string nev { get; set; }
        [Required]
        public string tipus_id { get; set; }
        [Required]
        public string kep { get; set; }
    }
}