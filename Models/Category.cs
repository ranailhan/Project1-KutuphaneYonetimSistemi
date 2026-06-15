using System.ComponentModel.DataAnnotations;

namespace KutuphaneYonetimSistemiMVC.Models
{

    public class Category
    {
        [Key]
        public int Id { get; set; }
        public string Name { get; set; }

        public ICollection<Book> Books { get; set; }
    }
}
