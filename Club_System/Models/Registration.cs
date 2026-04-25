using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Club_System.Models
{
    public class Registration
    {
        [Key]
        public int RegistrarId { get; set; }
        [Required]
        public DateOnly RegistrationDate {  get; set; } 
        public int MemberId { get; set; }
        [ForeignKey("MemberId")]
        public Member Member { get; set; }
        public int ActivityId { get; set; }
        [ForeignKey("ActivityId")]
        public ClubActivity Activity { get; set; }
    }
}
