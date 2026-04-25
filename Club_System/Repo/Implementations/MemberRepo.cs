using Club_System.Data;
using Club_System.Models;
using Club_System.Repo.Interfaces;

namespace Club_System.Repo.Implementations
{
    public class MemberRepo : IMemberRepo
    {
        protected readonly AppDbContext db;
        public MemberRepo(AppDbContext db)
        {
            this.db = db;
        }

        public void Add(Member member)
        {
            db.Members.Add(member);
        }

        public void Delete(int id)
        {
            var member = GetById(id);
            db.Members.Remove(member);
        }

        public List<Member> GetAll()
        {
            var list = db.Members.ToList();
            return list;
        }

        public Member GetById(int id)
        {
            var m = db.Members.Find(id);
            return m;
        }

        public void Save()
        {
            db.SaveChanges();
        }

        public void Update(Member member)
        {
            db.Members.Update(member);
        }
    }
}
