using Microsoft.EntityFrameworkCore;

namespace KutuphaneYonetimSistemiMVC.Models
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions dbContext) : base(dbContext)
        {

        }
        public DbSet<Book> Books { get; set; }
        public DbSet<Author> Authors { get; set; }
        public DbSet<Category> Categories { get; set; }
        public DbSet<User> Users { get; set; }
        public DbSet<BorrowInfo> BorrowInfos { get; set; }

    }
}
