using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace BooksAPP.Domain;

public class BooksDbFactory: IDesignTimeDbContextFactory<BooksDb>
{
    const string CONNECTIONSTRING = "data source=BooksDB";


    public BooksDb CreateDbContext(string[] args)
    {
        var optionsBuilder = new DbContextOptionsBuilder<BooksDb>();
        optionsBuilder.UseSqlite(CONNECTIONSTRING);
        return new BooksDb(optionsBuilder.Options);
    }
}