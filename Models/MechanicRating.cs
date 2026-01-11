using System.ComponentModel.DataAnnotations;

namespace proiect_medii_bun.Models
{
    public class MechanicRating
    {
        public int Id { get; set; }

        [Required]
        public int AppointmentId { get; set; }  // 1 rating per appointment

        [Required]
        public int MechanicId { get; set; }

        [Required]
        public string ClientUserId { get; set; } = "";

        [Range(1, 5)]
        public int Stars { get; set; }

        [StringLength(500)]
        public string? Comment { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.Now;
    }
}
