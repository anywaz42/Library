using Microsoft.EntityFrameworkCore;
using Library.Infrastructure.Models;

namespace Library.Infrastructure.Data;

public class LibraryContext : DbContext
{
    public LibraryContext(DbContextOptions<LibraryContext> options) : base(options) { }

    public DbSet<PersonModel> Persons => Set<PersonModel>();
    public DbSet<MemberModel> Members => Set<MemberModel>();
    public DbSet<LibrarianModel> Librarians => Set<LibrarianModel>();

    public DbSet<MemberProfileModel> MemberProfiles => Set<MemberProfileModel>();

    public DbSet<BookModel> Books => Set<BookModel>();
    public DbSet<AuthorModel> Authors => Set<AuthorModel>();
    public DbSet<BookAuthorModel> BookAuthors => Set<BookAuthorModel>();

    public DbSet<LoanModel> Loans => Set<LoanModel>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // ===== TPT inheritance =====
        modelBuilder.Entity<PersonModel>().ToTable("Persons");
        modelBuilder.Entity<MemberModel>().ToTable("Members");
        modelBuilder.Entity<LibrarianModel>().ToTable("Librarians");

        modelBuilder.Entity<PersonModel>()
            .HasIndex(p => p.Email)
            .IsUnique();

        // ===== 1-to-1: Member <-> MemberProfile =====
        modelBuilder.Entity<MemberModel>()
            .HasOne(m => m.Profile)
            .WithOne(p => p.Member)
            .HasForeignKey<MemberProfileModel>(p => p.MemberId)
            .OnDelete(DeleteBehavior.Cascade);

        // ===== 1-to-many: Member -> Loans =====
        modelBuilder.Entity<MemberModel>()
            .HasMany(m => m.Loans)
            .WithOne(l => l.Member)
            .HasForeignKey(l => l.MemberId)
            .OnDelete(DeleteBehavior.Cascade);

        // ===== 1-to-many: Book -> Loans =====
        modelBuilder.Entity<BookModel>()
            .HasMany(b => b.Loans)
            .WithOne(l => l.Book)
            .HasForeignKey(l => l.BookId)
            .OnDelete(DeleteBehavior.Restrict);

        // ===== many-to-many через join: BookAuthor =====
        modelBuilder.Entity<BookAuthorModel>()
            .HasKey(x => new { x.BookId, x.AuthorId });

        modelBuilder.Entity<BookAuthorModel>()
            .HasOne(x => x.Book)
            .WithMany(b => b.BookAuthors)
            .HasForeignKey(x => x.BookId);

        modelBuilder.Entity<BookAuthorModel>()
            .HasOne(x => x.Author)
            .WithMany(a => a.BookAuthors)
            .HasForeignKey(x => x.AuthorId);

        // ===== Book constraints =====
        modelBuilder.Entity<BookModel>()
            .HasIndex(b => b.Isbn)
            .IsUnique();

        base.OnModelCreating(modelBuilder);
    }
}
