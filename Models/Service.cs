using System.ComponentModel.DataAnnotations;

namespace proiect_medii_bun.Models
{
    public class Service
    {
        public int Id { get; set; }

        [Required]
        [StringLength(100)]
        public string Name { get; set; } = "";

        [StringLength(500)]
        public string? Description { get; set; }

        [Range(0, 100000)]
        public decimal Price { get; set; }

        [Range(30, 480)]
        public int DurationMinutes { get; set; } = 60;
    }
}
