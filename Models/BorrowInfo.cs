using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace KutuphaneYonetimSistemiMVC.Models
{
    public class BorrowInfo
    {
        [Key]
        public int Id { get; set; }

        // Üyenin talebi oluşturduğu tarih
        public DateTime RequestDate { get; set; }

        // Üyenin kaç gün ödünç almak istediği (süre, admin onayında başlar)
        [Range(1, 90, ErrorMessage = "Gün sayısı 1 ile 90 arasında olmalıdır.")]
        public int RequestedDays { get; set; }

        public BorrowStatus Status { get; set; }

        // Admin onayladığında dolar; sürenin başladığı tarih
        public DateTime? BorrowDate { get; set; }

        // Admin onayında hesaplanır: BorrowDate + RequestedDays
        public DateTime? DueDate { get; set; }

        // Kitap gerçekten iade edilip admin onayladığında dolar
        public DateTime? ReturnDate { get; set; }

        [ForeignKey(nameof(User))]
        public int UserId { get; set; }
        public ApplicationUser? User { get; set; }

        [ForeignKey(nameof(Book))]
        public int BookId { get; set; }
        public Book? Book { get; set; }
    }
}
