using Club_System.Data;
using Club_System.Models;
using Club_System.Repo.Interfaces;
using Microsoft.IdentityModel.Tokens;

namespace Club_System.Repo.Implementations
{
    public class ActivityRepo : IActivityRepo
    {
        protected readonly AppDbContext db;
        public ActivityRepo(AppDbContext dbContext)
        {
            this.db = dbContext;
        }
        public void Add(ClubActivity activity)
        {
            db.ClubActivities.Add(activity);
        }

        public void Delete(int id)
        {
            var c = GetById(id);
            db.ClubActivities.Remove(c);
        }

        public List<ClubActivity> GetAll(string? name)
        {
            var c = db.ClubActivities.AsQueryable();

            if(!name.IsNullOrEmpty())
            {
                c = c.Where(a => a.Name.Contains(name));
            }
            return c.ToList();
        }

        public ClubActivity GetById(int id)
        {
            var c = db.ClubActivities.Find(id);
            return c;
        }

        public void Save()
        {
            db.SaveChanges();
        }

        public void Update(ClubActivity activity)
        {
            db.ClubActivities.Update(activity);
        }
    }
}
