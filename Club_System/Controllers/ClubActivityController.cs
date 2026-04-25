using Club_System.Models;
using Club_System.Repo.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace Club_System.Controllers
{
    public class ClubActivityController : Controller
    {
        protected readonly IActivityRepo activityRepo;
        public ClubActivityController(IActivityRepo activityRepo)
        {
            this.activityRepo = activityRepo;
        }
        public IActionResult Index(string ? name)
        {
            var list = activityRepo.GetAll(name);
            return View(list);
        }
        public IActionResult Add()
        {
            return View();
        }
        [HttpPost]
        public IActionResult Add(ClubActivity activity)
        {
            activityRepo.Add(activity);
            activityRepo.Save();
            return RedirectToAction("Index");
        }
        public IActionResult Update(int id)
        {
            var c = activityRepo.GetById(id);
            return View(c);
        }
        [HttpPost]
        public IActionResult Update(ClubActivity activity)
        {
            activityRepo.Update(activity);
            activityRepo.Save();
            return RedirectToAction("Index");
        }
        public IActionResult Delete(int id)
        {
            activityRepo.Delete(id);
            activityRepo.Save();
            return RedirectToAction("Index");
        }

    }
}
