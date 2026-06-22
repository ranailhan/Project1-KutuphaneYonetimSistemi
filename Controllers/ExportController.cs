using KutuphaneYonetimSistemiMVC.Models;
using KutuphaneYonetimSistemiMVC.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using OfficeOpenXml;
using OfficeOpenXml.Style;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;

namespace KutuphaneYonetimSistemiMVC.Controllers
{
    [Authorize(Roles = "Admin")]
    public class ExportController : Controller
    {
        private const string ExcelContentType =
            "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet";

        private readonly ApplicationDbContext dbContext;

        public ExportController(ApplicationDbContext dbContext)
        {
            this.dbContext = dbContext;
        }

        // ---------------- Kitap Listesi ----------------

        public IActionResult BookListExcel()
        {
            var (headers, rows) = BookListData();
            return Excel("Kitap Listesi", headers, rows, "Kitap_Listesi");
        }

        public IActionResult BookListPdf()
        {
            var (headers, rows) = BookListData();
            return Pdf("Kitap Listesi", headers, rows, "Kitap_Listesi");
        }

        private (string[] headers, List<object[]> rows) BookListData()
        {
            var books = dbContext.Books
                .Include(b => b.Author)
                .Include(b => b.Category)
                .OrderBy(b => b.Title)
                .ToList();

            var headers = new[] { "Kitap Adı", "Yayın Yılı", "Stok", "Sayfa", "Yayıncı", "Yazar", "Kategori" };
            var rows = books.Select(b => new object[]
            {
                b.Title,
                b.PublishYear,
                b.Stock,
                b.PageCount,
                b.Publisher,
                b.Author?.Name ?? "-",
                b.Category?.Name ?? "-"
            }).ToList();

            return (headers, rows);
        }

        // ---------------- Ödünç Listesi ----------------

        public IActionResult BorrowListExcel(string status = "all")
        {
            var (title, fileBase, headers, rows) = BorrowListData(status);
            return Excel(title, headers, rows, fileBase);
        }

        public IActionResult BorrowListPdf(string status = "all")
        {
            var (title, fileBase, headers, rows) = BorrowListData(status);
            return Pdf(title, headers, rows, fileBase);
        }

        private (string title, string fileBase, string[] headers, List<object[]> rows) BorrowListData(string status)
        {
            var borrows = dbContext.BorrowInfos
                .Include(b => b.Book)
                .Include(b => b.User)
                .OrderBy(b => b.Status)
                .ThenByDescending(b => b.RequestDate)
                .AsEnumerable()
                .Where(b => MatchesStatusFilter(b, status))
                .ToList();

            var label = StatusFilterLabel(status);
            var title = status == "all" ? "Ödünç Listesi" : $"Ödünç Listesi - {label}";
            var fileBase = status == "all" ? "Odunc_Listesi" : $"Odunc_{SanitizeFileName(label)}";

            var headers = new[] { "Üye", "Kitap", "Talep Tarihi", "Gün", "Başlangıç", "Son İade", "Durum" };
            var rows = borrows.Select(b => new object[]
            {
                b.User?.UserName ?? "-",
                b.Book?.Title ?? "-",
                b.RequestDate.ToShortDateString(),
                b.RequestedDays,
                b.BorrowDate?.ToShortDateString() ?? "-",
                b.DueDate?.ToShortDateString() ?? "-",
                StatusText(b)
            }).ToList();

            return (title, fileBase, headers, rows);
        }

        private static bool MatchesStatusFilter(BorrowInfo b, string status)
        {
            var key = StatusKey(b);
            return status == "all" || key == status;
        }

        private static string StatusKey(BorrowInfo b)
        {
            if (b.Status == BorrowStatus.Pending) return "pending";
            if (b.Status == BorrowStatus.Returned) return "returned";
            if (b.Status == BorrowStatus.Active && b.DueDate != null && b.DueDate < DateTime.Now) return "late";
            return "active";
        }

        private static string StatusFilterLabel(string status) => status switch
        {
            "pending" => "Onay Bekleyen",
            "active" => "Ödünçte",
            "late" => "Gecikmiş",
            "returned" => "İade Edilen",
            _ => "Tümü"
        };

        private static string SanitizeFileName(string label) =>
            label.Replace(" ", "_").Replace("ı", "i").Replace("ş", "s").Replace("ğ", "g")
                 .Replace("ü", "u").Replace("ö", "o").Replace("ç", "c")
                 .Replace("İ", "I").Replace("Ş", "S").Replace("Ğ", "G")
                 .Replace("Ü", "U").Replace("Ö", "O").Replace("Ç", "C");

        private static string StatusText(BorrowInfo b)
        {
            if (b.Status == BorrowStatus.Pending) return "Onay Bekliyor";
            if (b.Status == BorrowStatus.Returned) return "İade Edildi";
            if (b.DueDate != null && b.DueDate < DateTime.Now) return "Gecikmiş";
            return "Ödünçte";
        }

        // ---------------- Kullanıcı Raporu ----------------

        public IActionResult UserReportExcel()
        {
            var (headers, rows) = UserReportData();
            return Excel("Kullanıcı Raporu", headers, rows, "Kullanici_Raporu");
        }

        public IActionResult UserReportPdf()
        {
            var (headers, rows) = UserReportData();
            return Pdf("Kullanıcı Raporu", headers, rows, "Kullanici_Raporu");
        }

        private (string[] headers, List<object[]> rows) UserReportData()
        {
            // Report/Users sayfasıyla aynı: Users LEFT JOIN BorrowInfos, kullanıcıya göre grupla.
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

            var headers = new[] { "Kullanıcı", "E-posta", "Toplam", "Aktif", "Geciken", "İade" };
            var rows = report.Select(u => new object[]
            {
                u.UserName,
                u.Email,
                u.TotalBorrows,
                u.ActiveBorrows,
                u.LateBorrows,
                u.ReturnedBorrows
            }).ToList();

            return (headers, rows);
        }

        // ---------------- Ortak üreticiler ----------------

        private FileContentResult Excel(string sheetName, string[] headers, List<object[]> rows, string fileBaseName)
        {
            using var package = new ExcelPackage();
            var ws = package.Workbook.Worksheets.Add(sheetName);

            // Başlık satırı
            for (int i = 0; i < headers.Length; i++)
            {
                ws.Cells[1, i + 1].Value = headers[i];
            }

            using (var range = ws.Cells[1, 1, 1, headers.Length])
            {
                range.Style.Font.Bold = true;
                range.Style.Fill.PatternType = ExcelFillStyle.Solid;
                range.Style.Fill.BackgroundColor.SetColor(System.Drawing.Color.FromArgb(41, 128, 185));
                range.Style.Font.Color.SetColor(System.Drawing.Color.White);
                range.Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
            }

            // Veri satırları
            int rowNumber = 2;
            foreach (var row in rows)
            {
                for (int c = 0; c < row.Length; c++)
                {
                    ws.Cells[rowNumber, c + 1].Value = row[c];
                }
                rowNumber++;
            }

            if (ws.Dimension != null)
            {
                ws.Cells[ws.Dimension.Address].AutoFitColumns();
            }

            var bytes = package.GetAsByteArray();
            return File(bytes, ExcelContentType, $"{fileBaseName}_{DateTime.Now:yyyyMMdd}.xlsx");
        }

        private FileContentResult Pdf(string title, string[] headers, List<object[]> rows, string fileBaseName)
        {
            var document = Document.Create(container =>
            {
                container.Page(page =>
                {
                    page.Size(PageSizes.A4.Landscape());
                    page.Margin(1.5f, Unit.Centimetre);
                    page.PageColor(Colors.White);
                    page.DefaultTextStyle(x => x.FontSize(10));

                    page.Header().Column(col =>
                    {
                        col.Item().Text(title).SemiBold().FontSize(18).FontColor(Colors.Blue.Medium);
                        col.Item().Text($"Oluşturulma: {DateTime.Now:dd.MM.yyyy HH:mm}")
                            .FontSize(9).FontColor(Colors.Grey.Medium);
                    });

                    page.Content().PaddingTop(10).Table(table =>
                    {
                        table.ColumnsDefinition(columns =>
                        {
                            foreach (var _ in headers)
                            {
                                columns.RelativeColumn();
                            }
                        });

                        table.Header(header =>
                        {
                            foreach (var h in headers)
                            {
                                header.Cell().Background(Colors.Grey.Lighten2).Padding(5).Text(h).Bold();
                            }
                        });

                        foreach (var row in rows)
                        {
                            foreach (var cell in row)
                            {
                                table.Cell()
                                    .BorderBottom(1).BorderColor(Colors.Grey.Lighten3)
                                    .Padding(5)
                                    .Text(cell?.ToString() ?? "");
                            }
                        }
                    });

                    page.Footer().AlignCenter().Text(x =>
                    {
                        x.Span("Sayfa ");
                        x.CurrentPageNumber();
                        x.Span(" / ");
                        x.TotalPages();
                    });
                });
            });

            var bytes = document.GeneratePdf();
            return File(bytes, "application/pdf", $"{fileBaseName}_{DateTime.Now:yyyyMMdd}.pdf");
        }
    }
}
