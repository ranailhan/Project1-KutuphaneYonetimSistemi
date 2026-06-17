using KutuphaneYonetimSistemiMVC.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace KutuphaneYonetimSistemiMVC.Controllers
{
    [Authorize(Roles = "Admin")]
    public class BorrowInfoController : Controller
    {
        private readonly ApplicationDbContext dbContext;
        public BorrowInfoController(ApplicationDbContext dbContext)
        {
            this.dbContext = dbContext;
        }

        public IActionResult Index()
        {
            var result = dbContext.BorrowInfos
         .Include(b => b.Book)
         .Include(b => b.User)
         .ToList();

            return View(result);
        }

        [HttpGet]
        public IActionResult Create()
        {
            ViewBag.Books = dbContext.Books.ToList();
            ViewBag.Users = dbContext.Users.ToList();
            return View();
        }

        [HttpPost]
        public IActionResult Create(BorrowInfo borrowInfo)
        {
            borrowInfo.BorrowDate = DateTime.Now;
            dbContext.BorrowInfos.Add(borrowInfo);
            dbContext.SaveChanges();
            return RedirectToAction("Index");
        }

        [HttpGet]
        public IActionResult Edit(int id)
        {
            var result = dbContext.BorrowInfos.Find(id);
            ViewBag.Books = dbContext.Books.ToList();
            ViewBag.Users = dbContext.Users.ToList();
            return View(result);
        }

        [HttpPost]
        public IActionResult Edit(BorrowInfo borrowInfo)
        {
            dbContext.BorrowInfos.Update(borrowInfo);
            dbContext.SaveChanges();
            return RedirectToAction("Index");
        }

        [HttpGet]
        public IActionResult Delete(int id)
        {
            var result = dbContext.BorrowInfos
                .Include(b => b.Book)
                .Include(b => b.User)
                .FirstOrDefault(b => b.Id == id);
            return View(result);
        }


        [HttpPost]
        public IActionResult Delete(BorrowInfo borrowInfo)
        {
            dbContext.BorrowInfos.Remove(borrowInfo);
            dbContext.SaveChanges();
            return RedirectToAction("Index");
        }

        [Authorize]
        [HttpPost]
        public IActionResult Borrow(int bookId, DateTime dueDate)
        {
            var userId = int.Parse(User.FindFirst("UserId").Value);

            var borrowInfo = new BorrowInfo
            {
                BookId = bookId,
                UserId = userId,
                BorrowDate = DateTime.Now,
                DueDate = dueDate
            };

            dbContext.BorrowInfos.Add(borrowInfo);
            dbContext.SaveChanges();

            return RedirectToAction("Index", "Home");
        }

        [HttpGet]

        public IActionResult Late()
        {
            var result = dbContext.BorrowInfos
                .Include(b => b.Book)
                .Include(b => b.User)
                .Where(b => b.ReturnDate == null && b.DueDate < DateTime.Now)
                .ToList();

            return View(result);
        }

    }
}
