using KutuphaneYonetimSistemiMVC.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace KutuphaneYonetimSistemiMVC.Controllers
{
    [Authorize(Roles = "Admin")]
    public class UserController : Controller
    {

        private readonly ApplicationDbContext dbContext;
        public UserController(ApplicationDbContext dbContext)
        {
            this.dbContext = dbContext;
        }

        public IActionResult Index()
        {
            var result = dbContext.Users.ToList();
            return View(result);
        }

        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Create(User user)
        {
            user.Role = "Member";
            dbContext.Users.Add(user);
            dbContext.SaveChanges();
            return RedirectToAction("Index");
        }

        [HttpGet]
        public IActionResult Edit(int id)
        {
            var result = dbContext.Users.Find(id);
            return View(result);
        }

        [HttpPost]
        public IActionResult Edit(User user)
        {
            var existingUser = dbContext.Users.Find(user.Id);
            existingUser.Username = user.Username;
            existingUser.Email = user.Email;
            existingUser.Role = user.Role;
            dbContext.SaveChanges();
            return RedirectToAction("Index");
        }

        [HttpGet]
        public IActionResult Delete(int id)
        {
            var result = dbContext.Users.Find(id);
            return View(result);
        }

        [HttpPost]
        public IActionResult Delete(User user)
        {
            dbContext.Users.Remove(user);
            dbContext.SaveChanges();
            return RedirectToAction("Index");
        }
    }
}
