using KutuphaneYonetimSistemiMVC.Models;
using KutuphaneYonetimSistemiMVC.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace KutuphaneYonetimSistemiMVC.Controllers
{
    [Authorize(Roles = "Admin")]
    public class ReportController : Controller
    {
        private readonly ApplicationDbContext dbContext;
        public ReportController(ApplicationDbContext dbContext)
        {
            this.dbContext = dbContext;
        }

        // Kitap Raporları: JOIN + GROUP BY kullanılarak hazırlanır.
        public IActionResult Books()
        {
            // Books JOIN Categories, kategoriye göre grupla
            var categories = (from b in dbContext.Books
                              join c in dbContext.Categories on b.CategoryId equals c.Id
                              group b by c.Name into g
                              select new CategoryReportViewModel
                              {
                                  CategoryName = g.Key,
                                  BookCount = g.Count(),
                                  TotalStock = g.Sum(x => x.Stock)
                              })
                             .OrderByDescending(x => x.BookCount)
                             .ToList();

            // Books JOIN Authors, yazara göre grupla
            var authors = (from b in dbContext.Books
                           join a in dbContext.Authors on b.AuthorId equals a.Id
                           group b by a.Name into g
                           select new AuthorReportViewModel
                           {
                               AuthorName = g.Key,
                               BookCount = g.Count(),
                               TotalStock = g.Sum(x => x.Stock)
                           })
                          .OrderByDescending(x => x.BookCount)
                          .ToList();

            // BorrowInfos JOIN Books JOIN Authors, kitaba göre grupla (en çok ödünç alınanlar)
            var popularBooks = (from bi in dbContext.BorrowInfos
                                join b in dbContext.Books on bi.BookId equals b.Id
                                join a in dbContext.Authors on b.AuthorId equals a.Id
                                group bi by new { b.Title, AuthorName = a.Name } into g
                                select new PopularBookReportViewModel
                                {
                                    Title = g.Key.Title,
                                    AuthorName = g.Key.AuthorName,
                                    BorrowCount = g.Count()
                                })
                               .OrderByDescending(x => x.BorrowCount)
                               .Take(10)
                               .ToList();

            var model = new BookReportViewModel
            {
                Categories = categories,
                Authors = authors,
                PopularBooks = popularBooks
            };

            return View(model);
        }

        // Kullanıcı Raporları: Users LEFT JOIN BorrowInfos, kullanıcıya göre grupla.
        public IActionResult Users()
        {
            var report = (from u in dbContext.Users
                          join bi in dbContext.BorrowInfos on u.Id equals bi.UserId into userBorrows
                          select new UserReportViewModel
                          {
                              UserName = u.UserName,
                              Email = u.Email,
                              TotalBorrows = userBorrows.Count(),
                              ActiveBorrows = userBorrows.Count(x => x.Status == BorrowStatus.Active),
                              LateBorrows = userBorrows.Count(x => x.Status == BorrowStatus.Active
                                  && x.DueDate != null && x.DueDate < DateTime.Now),
                              ReturnedBorrows = userBorrows.Count(x => x.Status == BorrowStatus.Returned)
                          })
                         .OrderByDescending(x => x.TotalBorrows)
                         .ToList();

            return View(report);
        }
    }
}
