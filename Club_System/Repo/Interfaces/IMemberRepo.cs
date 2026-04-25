using Club_System.Models;

namespace Club_System.Repo.Interfaces
{
    public interface IMemberRepo
    {
        public List<Member> GetAll();
        public Member GetById(int id);
        public void Add(Member member);
        public void Update(Member member);
        public void Delete(int id);
        public void Save();
    }
}
