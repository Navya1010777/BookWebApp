using Microsoft.EntityFrameworkCore;

namespace BookWebApp.Data
{
    public class BookWebAppContext : DbContext
    {
        public BookWebAppContext()
        {
        }
        public BookWebAppContext(DbContextOptions<BookWebAppContext> options)
            : base(options)
        {
        }

        // As many as DBSets you need for your application according to your models

        public DbSet<BookWebApp.Models.Book> Book { get; set; } = default!;
        public DbSet<BookWebApp.Models.Customer> Customer { get; set; } = default!;
        public DbSet<BookWebApp.Models.Sale> Sale { get; set; } = default!;

    }
}
