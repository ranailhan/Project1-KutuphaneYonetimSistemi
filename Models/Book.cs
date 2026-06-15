using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace KutuphaneYonetimSistemiMVC.Models
{
    public class Book
    {
        //d, Title,  PublishYear, Stock, AuthorId, CategoryId, PageCount, Publisher, CoverImageURL, Description
        [Key]
        public int Id { get; set; }
        public string Title { get; set; }
        public int PublishYear { get; set; }
        public int Stock { get; set; }
        public int PageCount { get; set; }
        public string Publisher { get; set; }
        public string? CoverImageURL { get; set; }
        public string Description { get; set; }


        public Author Author { get; set; }

        [ForeignKey(nameof(Author))]
        public int AuthorId { get; set; }


        public Category Category { get; set; }

        [ForeignKey(nameof(Category))]
        public int CategoryId { get; set; }

        
        

    }
}
