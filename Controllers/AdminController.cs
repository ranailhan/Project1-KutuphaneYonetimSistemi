using KutuphaneYonetimSistemiMVC.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace KutuphaneYonetimSistemiMVC.Controllers
{
    [Authorize(Roles = "Admin")]
    public class AdminController : Controller
    {


        private readonly ApplicationDbContext dbContext;
        public AdminController(ApplicationDbContext dbContext)
        {
            this.dbContext = dbContext;
        }

        public IActionResult Index()
        {
            ViewBag.TotalBooks = dbContext.Books.Count();
            ViewBag.TotalUsers = dbContext.Users.Count();
            ViewBag.PendingBorrows = dbContext.BorrowInfos.Count(b => b.Status == BorrowStatus.Pending);
            ViewBag.ActiveBorrows = dbContext.BorrowInfos.Count(b => b.Status == BorrowStatus.Active);
            ViewBag.LateBorrows = dbContext.BorrowInfos.Count(b => b.Status == BorrowStatus.Active && b.DueDate != null && b.DueDate < DateTime.Now);
            return View();
        }

    }
}

