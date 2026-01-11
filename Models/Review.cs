using System.ComponentModel.DataAnnotations;

namespace proiect_medii_bun.Models
{
    public class Review
    {
        public int Id { get; set; }

        [Required]
        public int MechanicId { get; set; }

        [Required]
        public string ClientUserId { get; set; } = "";

        [Range(1, 5)]
        public int Stars { get; set; }

        [StringLength(1000)]
        public string? Comment { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.Now;

        public Mechanic? Mechanic { get; set; }
    }
}
