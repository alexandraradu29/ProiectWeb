using System.ComponentModel.DataAnnotations;

namespace proiect_medii_bun.Models
{
    public class Message
    {
        public int Id { get; set; }

        [Required]
        public string SenderUserId { get; set; } = "";

        [Required]
        public string ReceiverUserId { get; set; } = "";

        [Required]
        [StringLength(1000)]
        public string Content { get; set; } = "";

        public DateTime SentAt { get; set; } = DateTime.Now;
    }
}
