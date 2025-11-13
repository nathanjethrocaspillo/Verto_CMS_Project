using System.ComponentModel.DataAnnotations;

namespace VertoWebApp.Models
{
    public class HomeContent
    {
        public int Id { get; set; }

        public string Section { get; set; } = string.Empty;

        public string? Title { get; set; }

        public string? Description { get; set; }

        public string? ImagePath { get; set; }

        public int DisplayOrder { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.Now;
    }
}

