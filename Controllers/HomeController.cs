using KutuphaneYonetimSistemiMVC.Models;
using KutuphaneYonetimSistemiMVC.ViewModels;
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

            var model = new IndexDashboardViewModel();
            model.TotalBorrowedBookCount = dbContext.BorrowInfos.Where(x => x.UserId == userId).Count();
            model.ActiveBorrowedBookCount = dbContext.BorrowInfos.Where(x => x.ReturnDate == null).Count();
            model.LateBorrowCount = dbContext.BorrowInfos.Count(x => x.UserId == userId && x.ReturnDate == null && x.DueDate < DateTime.Now);
            model.LastBorrowedBook = dbContext.BorrowInfos
            .Include(x => x.Book)
            .Where(x => x.UserId == userId)
            .OrderByDescending(x => x.BorrowDate)
            .Select(x => x.Book.Title)
            .FirstOrDefault();

            return View();
        }
    }
}
