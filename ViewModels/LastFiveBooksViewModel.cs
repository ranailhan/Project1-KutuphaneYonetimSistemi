namespace KutuphaneYonetimSistemiMVC.ViewModels
{
    public class LastFiveBooksViewModel
    {
        public string BookTitle { get; set; }

        public DateTime? BorrowDate { get; set; }

        public DateTime? DueDate { get; set; }

        public DateTime? ReturnDate { get; set; }
    }
}

