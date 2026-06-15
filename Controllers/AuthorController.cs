using KutuphaneYonetimSistemiMVC.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace KutuphaneYonetimSistemiMVC.Controllers
{
    [Authorize(Roles = "Admin")]
    public class AuthorController : Controller
    {
        //TODO: Yazar isiminde tıklanınca onun kitaplarının listelendiği bir sayfa olacak.
        // TODO: Çıkış yap eklenecek <a asp-controller="Login" asp-action="Logout">Çıkış Yap</a>
        private readonly ApplicationDbContext dbContext;
       
        public AuthorController(ApplicationDbContext dbContext)
        {
            this.dbContext = dbContext;
        }

        public IActionResult Index()
        {
            var results = dbContext.Authors.ToList();
            return View(results);
        }

        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Create(Author author)
        {
            dbContext.Authors.Add(author);
            dbContext.SaveChanges();
            return RedirectToAction("Index");
        }
        [HttpGet]
        public IActionResult Edit(int id)
        {
            var result = dbContext.Authors.Find(id);
            return View(result);

        }
        [HttpPost]
        public IActionResult Edit(Author author)
        {
            dbContext.Authors.Update(author);
            dbContext.SaveChanges();
            return RedirectToAction("Index");
        }
        [HttpGet]
        public IActionResult Delete(int id)
        {
            var result = dbContext.Authors.Find(id);
            return View(result);
        }

        [HttpPost]
        public IActionResult Delete(Author author)
        {
            dbContext.Remove(author);
            dbContext.SaveChanges();
            return RedirectToAction("Index");
        }
    }
}
