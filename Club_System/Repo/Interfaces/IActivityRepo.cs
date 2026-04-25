using Club_System.Models;

namespace Club_System.Repo.Interfaces
{
    public interface IActivityRepo
    {
        public List<ClubActivity> GetAll(string? name);
        public ClubActivity GetById(int id);
        public void Add(ClubActivity activity);
        public void Update(ClubActivity activity);
        public void Delete(int id);
        public void Save();
    }
}
