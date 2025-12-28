using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using System.IO;

namespace Library.Infrastructure.Data;

public class LibraryContextFactory
    : IDesignTimeDbContextFactory<LibraryContext>
{
    public LibraryContext CreateDbContext(string[] args)
    {
        var baseDir = AppContext.BaseDirectory;
        var dbPath = Path.Combine(baseDir, "library.db");

        var optionsBuilder = new DbContextOptionsBuilder<LibraryContext>();
        optionsBuilder.UseSqlite($"Data Source={dbPath}");

        return new LibraryContext(optionsBuilder.Options);
    }
}
