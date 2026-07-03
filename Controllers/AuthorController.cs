using KutuphaneYonetimSistemiMVC.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace KutuphaneYonetimSistemiMVC.Controllers
{
    [Authorize(Roles = "Admin")]
    public class AuthorController : Controller
    {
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

        // Yazar adına tıklanınca o yazarın kitaplarını listeler.
        [HttpGet]
        public IActionResult Books(int id)
        {
            var author = dbContext.Authors
                .Include(a => a.Books)
                .ThenInclude(b => b.Category)
                .FirstOrDefault(a => a.Id == id);

            if (author == null)
            {
                return NotFound();
            }

            return View(author);
        }

        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Create(Author author)
        {
            if (!ModelState.IsValid)
            {
                return View(author);
            }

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
            if (!ModelState.IsValid)
            {
                return View(author);
            }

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
            var hasBooks = dbContext.Books.Any(b => b.AuthorId == author.Id);
            if (hasBooks)
            {
                TempData["Error"] = "Bu yazarın kütüphanede kayıtlı kitapları bulunduğu için silinemez. Öncelikle yazarın kitaplarını silmeli veya güncellemelisiniz.";
                return RedirectToAction("Delete", new { id = author.Id });
            }

            dbContext.Remove(author);
            dbContext.SaveChanges();
            return RedirectToAction("Index");
        }
    }
}
