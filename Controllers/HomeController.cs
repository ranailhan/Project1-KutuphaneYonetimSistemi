using KutuphaneYonetimSistemiMVC.Models;
using KutuphaneYonetimSistemiMVC.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Diagnostics;
using System.Security.Claims;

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
            var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier));

            var myBorrows = dbContext.BorrowInfos
                .Include(x => x.Book)
                .ThenInclude(b => b.Category)
                .Where(x => x.UserId == userId)
                .ToList();

            var model = new IndexDashboardViewModel
            {
                TotalBorrowedBookCount = myBorrows.Count,
                ActiveBorrowedBookCount = myBorrows.Count(x => x.Status == BorrowStatus.Active),
                LateBorrowCount = myBorrows.Count(x => x.Status == BorrowStatus.Active && x.DueDate != null && x.DueDate < DateTime.Now),
                LastBorrowedBook = myBorrows
                    .OrderByDescending(x => x.RequestDate)
                    .Select(x => x.Book.Title)
                    .FirstOrDefault(),
                LastFiveBooksList = myBorrows
                    .OrderByDescending(x => x.RequestDate)
                    .Take(5)
                    .Select(x => new LastFiveBooksViewModel
                    {
                        BookTitle = x.Book.Title,
                        BorrowDate = x.BorrowDate,
                        DueDate = x.DueDate,
                        ReturnDate = x.ReturnDate
                    })
                    .ToList(),
                CategoryStatisticList = myBorrows
                    .Where(x => x.Book.Category != null)
                    .GroupBy(x => x.Book.Category.Name)
                    .Select(g => new CategoryStatisticViewModel
                    {
                        CategoryName = g.Key,
                        BorrowCount = g.Count()
                    })
                    .OrderByDescending(c => c.BorrowCount)
                    .Take(5)
                    .ToList()
            };

            return View(model);
        }

        public IActionResult Catalog()
        {
            var books = dbContext.Books
                .Include(b => b.Author)
                .Include(b => b.Category)
                .ToList();

            return View(books);
        }

        public IActionResult MyBooks()
        {
            var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier));

            var borrows = dbContext.BorrowInfos
                .Include(b => b.Book)
                .Where(b => b.UserId == userId)
                .OrderByDescending(b => b.BorrowDate)
                .ToList();

            return View(borrows);
        }

        [AllowAnonymous]
        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel
            {
                RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier
            });
        }
    }
}
