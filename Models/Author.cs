using System.ComponentModel.DataAnnotations;

namespace KutuphaneYonetimSistemiMVC.Models
{
    public class Author
    {
        //: Id, Name
        [Key]
        public int Id { get; set; }
        public string Name { get; set; }

        public ICollection<Book> Books { get; set; }
    }
}
