using System.ComponentModel.DataAnnotations;

namespace KutuphaneYonetimSistemiMVC.Models
{
    public class Author
    {
        [Key]
        public int Id { get; set; }

        [Required(ErrorMessage = "Yazar adı zorunludur.")]
        [StringLength(150, ErrorMessage = "Yazar adı en fazla 150 karakter olabilir.")]
        public string Name { get; set; }

        public ICollection<Book> Books { get; set; } = new List<Book>();
    }
}
