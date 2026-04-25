using Club_System.Data;
using Club_System.Models;
using Club_System.Repo.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Club_System.Repo.Implementations
{
    public class RegistrationRepo : IRegistrationRepo
    {
        protected readonly AppDbContext db;
        public RegistrationRepo(AppDbContext db)
        {
            this.db = db;
        }

        public void Add(Registration registration)
        {
            db.Registrations.Add(registration);
        }

        public void Delete(int id)
        {
            var registration = GetById(id);
            db.Registrations.Remove(registration);
        }

        public List<Registration> GetAll()
        {
            var list = db.Registrations
                .Include(x => x.Member)
                .Include(x => x.Activity)
                .ToList();
            return list;
        }

        public Registration GetById(int id)
        {
            var registration = db.Registrations.Include(x => x.Member).Include(x => x.Activity)
                .FirstOrDefault(x => x.MemberId == id);
            return registration;
        }

        public void Save()
        {
            db.SaveChanges();
        }

        public void Update(Registration registration)
        {
            db.Registrations.Update(registration);
        }
    }
}
