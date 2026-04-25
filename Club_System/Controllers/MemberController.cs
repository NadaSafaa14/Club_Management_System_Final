using Club_System.Models;
using Club_System.Repo.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace Club_System.Controllers
{
    public class MemberController : Controller
    {
        protected readonly IMemberRepo memberRepo;
        public MemberController(IMemberRepo memberRepo)
        {
            this.memberRepo = memberRepo;
        }

        public IActionResult Index()
        {
            var members = memberRepo.GetAll();
            return View(members);
        }
        public IActionResult Add()
        {
            return View();
        }
        [HttpPost]
        public IActionResult Add(Member member)
        {
            if(!ModelState.IsValid)
            {
                return View(member);
            }
            memberRepo.Add(member);
            memberRepo.Save();
            return RedirectToAction("Index");
        }
        public IActionResult Update(int id)
        {
            var member = memberRepo.GetById(id);
            return View(member);
        }
        [HttpPost]
        public IActionResult Update(Member member)
        {
            if(!ModelState.IsValid)
            {
                return View(member);
            }
            memberRepo.Update(member);
            memberRepo.Save();
            return RedirectToAction("Index");
        }
        public IActionResult Delete(int id)
        {
            memberRepo.Delete(id);
            memberRepo.Save();
            return RedirectToAction("Index");
        }
    }
}
