namespace KutuphaneYonetimSistemiMVC.ViewModels
{
    public class IndexDashboardViewModel
    {
        public int TotalBorrowedBookCount { get; set; }
        public int ActiveBorrowedBookCount { get; set; }
        public int LateBorrowCount { get; set; }

        public string? LastBorrowedBook {  get; set; }

        public List<CategoryStatisticViewModel> CategoryStatisticList { get; set; }
        public List<LastFiveBooksViewModel> LastFiveBooksList { get; set; }
    }
}
