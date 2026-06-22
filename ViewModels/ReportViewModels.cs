namespace KutuphaneYonetimSistemiMVC.ViewModels
{
    // Kategoriye göre kitap dağılımı (Books JOIN Categories, GROUP BY kategori)
    public class CategoryReportViewModel
    {
        public string CategoryName { get; set; }
        public int BookCount { get; set; }
        public int TotalStock { get; set; }
    }

    // Yazara göre kitap dağılımı (Books JOIN Authors, GROUP BY yazar)
    public class AuthorReportViewModel
    {
        public string AuthorName { get; set; }
        public int BookCount { get; set; }
        public int TotalStock { get; set; }
    }

    // En çok ödünç alınan kitaplar (BorrowInfos JOIN Books JOIN Authors, GROUP BY kitap)
    public class PopularBookReportViewModel
    {
        public string Title { get; set; }
        public string AuthorName { get; set; }
        public int BorrowCount { get; set; }
    }

    // Kitap raporları sayfasının tüm bölümleri
    public class BookReportViewModel
    {
        public List<CategoryReportViewModel> Categories { get; set; } = new();
        public List<AuthorReportViewModel> Authors { get; set; } = new();
        public List<PopularBookReportViewModel> PopularBooks { get; set; } = new();
    }

    // Kullanıcı bazlı ödünç istatistikleri (Users LEFT JOIN BorrowInfos, GROUP BY kullanıcı)
    public class UserReportViewModel
    {
        public string UserName { get; set; }
        public string Email { get; set; }
        public int TotalBorrows { get; set; }
        public int ActiveBorrows { get; set; }
        public int LateBorrows { get; set; }
        public int ReturnedBorrows { get; set; }
    }
}
