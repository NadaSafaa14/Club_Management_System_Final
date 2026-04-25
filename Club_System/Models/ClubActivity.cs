using System.ComponentModel.DataAnnotations;

namespace Club_System.Models
{
    public class ClubActivity
    {
        [Key]
        public int ActivityId { get; set; }
        [Required]
        public string Name { get; set; }
        [Required]
        public string Type { get; set; }
        [Required]
        public int Duration { get; set; }

        public List<Registration> Registrations { get; set; } = new List<Registration>();
    }
}
