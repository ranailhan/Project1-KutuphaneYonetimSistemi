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
            public IActionResult Edit(int id)
            {
                var result = dbContext.Users.Find(id);
                return View(result);
            }

            [HttpPost]
            public IActionResult Edit(User user)
            {
                dbContext.Users.Update(user);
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
