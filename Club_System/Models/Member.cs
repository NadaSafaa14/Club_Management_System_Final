using System.ComponentModel.DataAnnotations;

namespace Club_System.Models
{
    public class Member
    {
        [Key]
        public int MemberId { get; set; }
        [Required]
        public string Name { get; set; }
        [Required]
        [MinLength(11)]
        [MaxLength(11)]
        public string Phone { get; set; }

        public List<Registration> Registrations { get; set; } = new List<Registration>();

    }
}
