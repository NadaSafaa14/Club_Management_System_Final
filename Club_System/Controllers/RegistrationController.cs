using Club_System.Models;
using Club_System.Repo.Interfaces;
using Club_System.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore.Internal;

namespace Club_System.Controllers
{
    public class RegistrationController : Controller
    {
        protected readonly IRegistrationRepo registrationRepo;
        protected readonly IActivityRepo activityRepo;
        protected readonly IMemberRepo memberRepo;

        public RegistrationController(IRegistrationRepo registration , IMemberRepo member , IActivityRepo activity)
        {
            registrationRepo = registration;
            activityRepo = activity;
            memberRepo = member;
        }
        public IActionResult Index()
        {
            var list = registrationRepo.GetAll();
            return View(list);
        }
        public IActionResult Add()
        {
            var vm = new RegistrationVM
            {
                members = memberRepo.GetAll(),
                clubActivities = activityRepo.GetAll(null)
            };
            return View(vm);
        }
        [HttpPost]
        public IActionResult Add(RegistrationVM vm)
        {
            var registration = new Registration
            {
                RegistrarId = vm.RegistrationId,
                ActivityId = vm.ActivityId,
                RegistrationDate = vm.RegistrationDate
            };
            registrationRepo.Add(registration);
            registrationRepo.Save();
            return RedirectToAction("Index");
        }
        public IActionResult Update(int id)
        {
            var reg = registrationRepo.GetById(id);
            var vm = new RegistrationVM
            {
                RegistrationId = reg.RegistrarId,
                clubActivities = activityRepo.GetAll(null),
                members = memberRepo.GetAll(),
                RegistrationDate = reg.RegistrationDate,
                ActivityId = reg.ActivityId,
                MemberId = reg.MemberId
            };
            return View(vm);
        }
        [HttpPost]
        public IActionResult Update(RegistrationVM vm)
        {
            var reg = new Registration
            {
                RegistrarId = vm.RegistrationId,
                RegistrationDate = vm.RegistrationDate,
                ActivityId = vm.ActivityId,
                MemberId = vm.MemberId
            };
            registrationRepo.Update(reg);
            registrationRepo.Save();
            return RedirectToAction("Index");
        }
        public IActionResult Delete(int id)
        {
            registrationRepo.Delete(id);
            registrationRepo.Save();
            return RedirectToAction("Index");
        }
    }
}
