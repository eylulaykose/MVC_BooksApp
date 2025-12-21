using Microsoft.EntityFrameworkCore;

namespace BooksAPP.Domain;

public class BooksDb: DbContext
{
    public DbSet<Book> Books { get; set; }
    public DbSet<Author> Authors { get; set; }
    public DbSet<Genre> Genres { get; set; }
    public DbSet<BookGenre> BookGenres { get; set; }
    
    public BooksDb(DbContextOptions<BooksDb> options) : base(options)
    {
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        
        modelBuilder.Entity<Genre>().HasIndex(g => g.Name).IsUnique();
        modelBuilder.Entity<Book>().HasIndex(b => b.Name);
        modelBuilder.Entity<Author>().HasIndex(a => new { a.FirstName, a.LastName });
        
                                            //Relationship Configurations
                                            
        // Book -> BookGenre İlişkisi
        modelBuilder.Entity<BookGenre>()
            .HasOne(x => x.Book)
            .WithMany(x => x.BookGenres)
            .HasForeignKey(x => x.BookId); 

        //Genre -> BookGenre İlişkisi 
        modelBuilder.Entity<BookGenre>()
            .HasOne(x => x.Genre)
            .WithMany(x => x.BookGenres)
            .HasForeignKey(x => x.GenreId); 
        
        // Author -> Book İlişkisi (Eksik kalmıştı, ekledim)
        modelBuilder.Entity<Book>()
            .HasOne(b => b.Author)
            .WithMany(a => a.Books)
            .HasForeignKey(b => b.AuthorId)
            .OnDelete(DeleteBehavior.NoAction);

        //Decimal Hassasiyet Ayarı
        modelBuilder.Entity<Book>()
            .Property(b => b.Price)
            .HasPrecision(18, 2);

        base.OnModelCreating(modelBuilder);
    }
}