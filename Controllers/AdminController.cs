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
                ViewBag.TotalBorrows = dbContext.BorrowInfos.Count();
                ViewBag.ActiveBorrows = dbContext.BorrowInfos.Count(b => b.ReturnDate == null);
                ViewBag.LateBorrows = dbContext.BorrowInfos.Count(b => b.ReturnDate == null && b.DueDate < DateTime.Now);
                return View();
            }
        }
    }

