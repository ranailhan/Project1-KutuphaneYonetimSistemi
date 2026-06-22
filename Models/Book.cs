using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace KutuphaneYonetimSistemiMVC.Models
{
    public class Book
    {
        [Key]
        public int Id { get; set; }

        [Required(ErrorMessage = "Kitap adı zorunludur.")]
        [StringLength(200, ErrorMessage = "Kitap adı en fazla 200 karakter olabilir.")]
        public string Title { get; set; }

        [Range(1, 9999, ErrorMessage = "Geçerli bir yayın yılı giriniz.")]
        public int PublishYear { get; set; }

        [Range(0, int.MaxValue, ErrorMessage = "Stok negatif olamaz.")]
        public int Stock { get; set; }

        [Range(1, int.MaxValue, ErrorMessage = "Sayfa sayısı en az 1 olmalıdır.")]
        public int PageCount { get; set; }

        [Required(ErrorMessage = "Yayınevi zorunludur.")]
        public string Publisher { get; set; }

        public string? CoverImageURL { get; set; }

        [Required(ErrorMessage = "Açıklama zorunludur.")]
        public string Description { get; set; }


        public Author? Author { get; set; }

        [ForeignKey(nameof(Author))]
        public int AuthorId { get; set; }


        public Category? Category { get; set; }

        [ForeignKey(nameof(Category))]
        public int CategoryId { get; set; }
    }
}
