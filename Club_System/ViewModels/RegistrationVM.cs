using Club_System.Models;

namespace Club_System.ViewModels
{
    public class RegistrationVM
    {
        public int RegistrationId { get; set; }
        public DateOnly RegistrationDate { get; set; }
        public int MemberId { get; set; }
        public int ActivityId { get; set; }
        public List<Member>? members { get; set; } = new List<Member>();
        public List<ClubActivity>? clubActivities { get; set; } = new List<ClubActivity>();
    }
}
