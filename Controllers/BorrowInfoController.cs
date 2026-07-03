using KutuphaneYonetimSistemiMVC.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace KutuphaneYonetimSistemiMVC.Controllers
{
    [Authorize]
    public class BorrowInfoController : Controller
    {
        private readonly ApplicationDbContext dbContext;
        public BorrowInfoController(ApplicationDbContext dbContext)
        {
            this.dbContext = dbContext;
        }

        [Authorize(Roles = "Admin")]
        public IActionResult Index()
        {
            var result = dbContext.BorrowInfos
                .Include(b => b.Book)
                .Include(b => b.User)
                .OrderBy(b => b.Status)
                .ThenByDescending(b => b.RequestDate)
                .ToList();

            return View(result);
        }

        // Üye: ödünç talebi oluşturur (gün bazında, onay bekler).
        [HttpPost]
        public IActionResult Borrow(int bookId, int days)
        {
            var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier));

            // Aynı kitabın halihazırda onay bekleyen veya aktif ödünç kaydı olup olmadığını kontrol et.
            var hasExisting = dbContext.BorrowInfos.Any(b => 
                b.UserId == userId && 
                b.BookId == bookId && 
                (b.Status == BorrowStatus.Pending || b.Status == BorrowStatus.Active));

            if (hasExisting)
            {
                TempData["Error"] = "Bu kitap için halihazırda aktif veya onay bekleyen bir talebiniz bulunmaktadır.";
                return RedirectToAction("MyBooks", "Home");
            }

            if (days < 1)
            {
                days = 1;
            }
            else if (days > 90)
            {
                days = 90;
            }

            var borrowInfo = new BorrowInfo
            {
                BookId = bookId,
                UserId = userId,
                RequestDate = DateTime.Now,
                RequestedDays = days,
                Status = BorrowStatus.Pending
            };

            dbContext.BorrowInfos.Add(borrowInfo);
            dbContext.SaveChanges();

            return RedirectToAction("MyBooks", "Home");
        }

        // Admin: bekleyen talebi onaylar -> süre başlar, stok düşer.
        [Authorize(Roles = "Admin")]
        [HttpPost]
        public IActionResult Approve(int id)
        {
            var borrow = dbContext.BorrowInfos.Include(b => b.Book).FirstOrDefault(b => b.Id == id);
            if (borrow == null || borrow.Book == null)
            {
                return NotFound();
            }

            if (borrow.Status == BorrowStatus.Pending)
            {
                if (borrow.Book.Stock <= 0)
                {
                    TempData["Error"] = "Bu kitabın stoğu kalmadığı için talep onaylanamadı.";
                    return RedirectToAction("Index");
                }

                borrow.Status = BorrowStatus.Active;
                borrow.BorrowDate = DateTime.Now;
                borrow.DueDate = DateTime.Now.AddDays(borrow.RequestedDays);
                borrow.Book.Stock -= 1;
                dbContext.SaveChanges();
            }

            return RedirectToAction("Index");
        }

        // Admin: kitabın iadesini onaylar -> stok geri eklenir.
        [Authorize(Roles = "Admin")]
        [HttpPost]
        public IActionResult Return(int id)
        {
            var borrow = dbContext.BorrowInfos.Include(b => b.Book).FirstOrDefault(b => b.Id == id);
            if (borrow == null || borrow.Book == null)
            {
                return NotFound();
            }

            if (borrow.Status == BorrowStatus.Active)
            {
                borrow.Status = BorrowStatus.Returned;
                borrow.ReturnDate = DateTime.Now;
                borrow.Book.Stock += 1;
                dbContext.SaveChanges();
            }

            return RedirectToAction("Index");
        }

        [Authorize(Roles = "Admin")]
        [HttpGet]
        public IActionResult Create()
        {
            ViewBag.Books = dbContext.Books.ToList();
            ViewBag.Users = dbContext.Users.ToList();
            return View();
        }

        // Admin'in elle oluşturduğu ödünç doğrudan onaylı (Active) sayılır.
        [Authorize(Roles = "Admin")]
        [HttpPost]
        public IActionResult Create(BorrowInfo borrowInfo)
        {
            if (!ModelState.IsValid)
            {
                ViewBag.Books = dbContext.Books.ToList();
                ViewBag.Users = dbContext.Users.ToList();
                return View(borrowInfo);
            }

            var book = dbContext.Books.Find(borrowInfo.BookId);
            if (book == null || book.Stock <= 0)
            {
                TempData["Error"] = "Seçilen kitabın stoğu yok.";
                ViewBag.Books = dbContext.Books.ToList();
                ViewBag.Users = dbContext.Users.ToList();
                return View(borrowInfo);
            }

            if (borrowInfo.RequestedDays < 1)
            {
                borrowInfo.RequestedDays = 1;
            }

            borrowInfo.RequestDate = DateTime.Now;
            borrowInfo.Status = BorrowStatus.Active;
            borrowInfo.BorrowDate = DateTime.Now;
            borrowInfo.DueDate = DateTime.Now.AddDays(borrowInfo.RequestedDays);
            book.Stock -= 1;

            dbContext.BorrowInfos.Add(borrowInfo);
            dbContext.SaveChanges();
            return RedirectToAction("Index");
        }

        [Authorize(Roles = "Admin")]
        [HttpGet]
        public IActionResult Edit(int id)
        {
            var result = dbContext.BorrowInfos.Find(id);
            ViewBag.Books = dbContext.Books.ToList();
            ViewBag.Users = dbContext.Users.ToList();
            return View(result);
        }

        [Authorize(Roles = "Admin")]
        [HttpPost]
        public IActionResult Edit(BorrowInfo borrowInfo)
        {
            var existing = dbContext.BorrowInfos
                .Include(b => b.Book)
                .FirstOrDefault(b => b.Id == borrowInfo.Id);

            if (existing == null)
            {
                return NotFound();
            }

            // UserId ve BookId'nin değiştirilmesine izin verilmiyor (stok tutarlılığı için disabled yapıldı)
            existing.RequestedDays = borrowInfo.RequestedDays;
            existing.DueDate = borrowInfo.DueDate;

            // İade tarihi değişimi yönetimi
            if (existing.ReturnDate == null && borrowInfo.ReturnDate != null)
            {
                // Kitap iade edildi olarak işaretlendi
                existing.Status = BorrowStatus.Returned;
                if (existing.Book != null)
                {
                    existing.Book.Stock += 1;
                }
            }
            else if (existing.ReturnDate != null && borrowInfo.ReturnDate == null)
            {
                // İade geri çekildi, tekrar aktif yapılıyor
                existing.Status = BorrowStatus.Active;
                if (existing.Book != null)
                {
                    existing.Book.Stock -= 1;
                }
            }

            existing.ReturnDate = borrowInfo.ReturnDate;
            dbContext.SaveChanges();
            return RedirectToAction("Index");
        }

        [Authorize(Roles = "Admin")]
        [HttpGet]
        public IActionResult Delete(int id)
        {
            var result = dbContext.BorrowInfos
                .Include(b => b.Book)
                .Include(b => b.User)
                .FirstOrDefault(b => b.Id == id);
            return View(result);
        }

        [Authorize(Roles = "Admin")]
        [HttpPost]
        public IActionResult Delete(BorrowInfo borrowInfo)
        {
            var existing = dbContext.BorrowInfos
                .Include(b => b.Book)
                .FirstOrDefault(b => b.Id == borrowInfo.Id);

            if (existing != null)
            {
                // Aktif bir ödünç silinirse stok geri eklenir (tutarlılık için).
                if (existing.Status == BorrowStatus.Active && existing.Book != null)
                {
                    existing.Book.Stock += 1;
                }

                dbContext.BorrowInfos.Remove(existing);
                dbContext.SaveChanges();
            }

            return RedirectToAction("Index");
        }
    }
}
