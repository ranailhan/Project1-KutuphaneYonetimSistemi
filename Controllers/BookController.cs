using KutuphaneYonetimSistemiMVC.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using NuGet.Versioning;

namespace KutuphaneYonetimSistemiMVC.Controllers
{
    [Authorize(Roles = "Admin")]
    public class BookController : Controller
    {
        private readonly ApplicationDbContext dbContext;

        public BookController(ApplicationDbContext dbContext)
        {
            this.dbContext = dbContext;
        }

        public IActionResult Index()
        {
            var results = dbContext.Books.Include(a => a.Author).Include(b => b.Category).ToList();
            return View(results);
        }
        [HttpGet]
        public IActionResult Create()
        {
            ViewBag.Authors = dbContext.Authors.ToList();
            ViewBag.Categories = dbContext.Categories.ToList();
            return View();
        }
        [HttpPost]
        public IActionResult Create(Book book)
        {
            if (!ModelState.IsValid)
            {
                ViewBag.Authors = dbContext.Authors.ToList();
                ViewBag.Categories = dbContext.Categories.ToList();
                return View(book);
            }

            dbContext.Books.Add(book);
            dbContext.SaveChanges();
            return RedirectToAction("Index");
        }
        [HttpGet]
        public IActionResult Edit(int id)
        {
            var result = dbContext.Books.Find(id);
            if (result == null)
            {
                return NotFound();
            }

            ViewBag.Authors = dbContext.Authors.Select(a => new SelectListItem
            {
                Value = a.Id.ToString(),
                Text = a.Name,
                Selected = (a.Id == result.AuthorId) // Hangi yazarın seçili geleceğini burada belirliyoruz
            }).ToList();

            ViewBag.Categories = dbContext.Categories.Select(c => new SelectListItem
            {
                Value = c.Id.ToString(),
                Text = c.Name,
                Selected = (c.Id == result.CategoryId)
            }).ToList();

            return View(result);
        }
        [HttpPost]
        public IActionResult Edit(Book book)
        {
            if (!ModelState.IsValid)
            {
                ViewBag.Authors = dbContext.Authors.Select(a => new SelectListItem
                {
                    Value = a.Id.ToString(),
                    Text = a.Name,
                    Selected = (a.Id == book.AuthorId)
                }).ToList();

                ViewBag.Categories = dbContext.Categories.Select(c => new SelectListItem
                {
                    Value = c.Id.ToString(),
                    Text = c.Name,
                    Selected = (c.Id == book.CategoryId)
                }).ToList();

                return View(book);
            }

            dbContext.Books.Update(book);
            dbContext.SaveChanges();
            return RedirectToAction("Index");
        }
        [HttpGet]
        public IActionResult Delete(int id)
        {
            var result = dbContext.Books
                .Include(b => b.Author)
                .Include(b => b.Category)
                .FirstOrDefault(b => b.Id == id);
            if (result == null)
            {
                return NotFound();
            }

            return View(result);
        }

        
        [HttpPost]
        public IActionResult Delete(Book book)
        {
            var hasBorrows = dbContext.BorrowInfos.Any(b => b.BookId == book.Id);
            if (hasBorrows)
            {
                TempData["Error"] = "Bu kitap kütüphane geçmişinde ödünç kaydı bulunduğu için silinemez. Dilerseniz sadece stok sayısını sıfırlayabilirsiniz.";
                return RedirectToAction("Delete", new { id = book.Id });
            }

            dbContext.Remove(book);
            dbContext.SaveChanges();
            return RedirectToAction("Index");
        }
    }
}
