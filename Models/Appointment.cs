using System.ComponentModel.DataAnnotations;

namespace proiect_medii_bun.Models
{
    public class Appointment
    {
        public int Id { get; set; }

        [Required]
        public string ClientUserId { get; set; } = "";

        [Required]
        public int MechanicId { get; set; }

        [Required]
        public int ServiceId { get; set; }

        [Required]
        public DateTime AppointmentDate { get; set; }

        [StringLength(500)]
        public string? Notes { get; set; }
        public AppointmentStatus Status { get; set; } = AppointmentStatus.Pending;


        // navigație (opțional, dar util)
        public Mechanic? Mechanic { get; set; }
        public Service? Service { get; set; }
    }
}
