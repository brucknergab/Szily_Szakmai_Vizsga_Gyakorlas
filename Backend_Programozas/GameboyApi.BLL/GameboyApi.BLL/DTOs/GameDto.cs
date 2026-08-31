using System;
using System.Collections.Generic;
using System.Text;

namespace GameboyApi.BLL.DTOs
{
    public class GameDto
    {
        public int Id { get; set; }
        public string Title { get; set; } = null!;
        public string Type { get; set; } = null!;
        public string Description { get; set; } = string.Empty;
        public string ImagineUrl { get; set; } = string.Empty;
    }
}