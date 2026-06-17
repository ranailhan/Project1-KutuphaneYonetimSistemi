using KutuphaneYonetimSistemiMVC.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace KutuphaneYonetimSistemiMVC.Controllers
{
    [Authorize]
    public class HomeController : Controller
    {
        private readonly ApplicationDbContext dbContext;
        public HomeController(ApplicationDbContext dbContext)
        {
            this.dbContext = dbContext;
        }
        public IActionResult Index()
        {
            var userId = int.Parse(User.FindFirst("UserId").Value);

            ViewBag.Books = dbContext.Books
                .Include(b => b.Author)
                .Include(b => b.Category)
                .ToList();

            ViewBag.Borrows = dbContext.BorrowInfos
                .Include(b => b.Book)
                .Where(b => b.UserId == userId)
                .ToList();

            return View();
        }
    }
}
