using System.ComponentModel.DataAnnotations;

namespace proiect_medii_bun.Models
{
    public class Mechanic
    {
        public int Id { get; set; }

        [Required]
        public string UserId { get; set; } = "";   // legătură la contul din Identity

        [Required]
        [StringLength(120)]
        public string FullName { get; set; } = "";

        [StringLength(120)]
        public string? Specialization { get; set; }

        // opțional (îl calculăm din reviews mai târziu)
        [Range(0, 5)]
        public double Rating { get; set; }

        [StringLength(300)]
        public string? PhotoUrl { get; set; }
        
    }
}
