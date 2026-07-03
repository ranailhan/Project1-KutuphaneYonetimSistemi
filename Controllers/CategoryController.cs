using KutuphaneYonetimSistemiMVC.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System;

namespace KutuphaneYonetimSistemiMVC.Controllers
{
    [Authorize(Roles = "Admin")]
    public class CategoryController : Controller
    {
        private readonly ApplicationDbContext dbContext;
        public CategoryController(ApplicationDbContext dbContext)
        {
            this.dbContext = dbContext;
        }

        public IActionResult Index()
        {
            var results = dbContext.Categories.Include(c => c.Books).ToList();
            return View(results);
        }

        [HttpGet]
        public IActionResult Create()
        {
            return View();

        }
        [HttpPost]
        public IActionResult Create(Category category)
        {
            if (!ModelState.IsValid)
            {
                return View(category);
            }

            dbContext.Categories.Add(category);
            dbContext.SaveChanges();
            return RedirectToAction("Index");
        }
        [HttpGet]
        public IActionResult Edit(int id)
        {
            var result = dbContext.Categories.Find(id);
            return View(result);

        }
        [HttpPost]
        public IActionResult Edit(Category category)
        {
            if (!ModelState.IsValid)
            {
                return View(category);
            }

            dbContext.Categories.Update(category);
            dbContext.SaveChanges();
            return RedirectToAction("Index");
        }
        [HttpGet]
        public IActionResult Delete(int id)
        {
            var result = dbContext.Categories.Find(id);
            return View(result);
        }

        [HttpPost]
        public IActionResult Delete(Category category)
        {
            var hasBooks = dbContext.Books.Any(b => b.CategoryId == category.Id);
            if (hasBooks)
            {
                TempData["Error"] = "Bu kategoriye ait kitaplar bulunduğu için silinemez. Öncelikle bu kategorideki kitapları silmeli veya başka bir kategoriye taşımalısınız.";
                return RedirectToAction("Delete", new { id = category.Id });
            }

            dbContext.Remove(category);
            dbContext.SaveChanges();
            return RedirectToAction("Index");
        }
    }
}
