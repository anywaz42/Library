using Library.Infrastructure.Data;
using Library.Infrastructure.Models;
using Library.Infrastructure.Repositories;
using Library.Infrastructure.Services;
using Microsoft.EntityFrameworkCore;
using System.IO;


var dbPath = Path.Combine(
    AppContext.BaseDirectory,
    "library.db"
);

Console.WriteLine($"DB PATH: {dbPath}");

var options = new DbContextOptionsBuilder<LibraryContext>()
    .UseSqlite($"Data Source={dbPath}")
    .Options;

using var context = new LibraryContext(options);

context.Database.Migrate();

// ===== Ensure DB created / or use migrations (recommended) =====
// context.Database.EnsureCreated();

var uow = new UnitOfWork(context);

// Репозиторії
var bookRepo = new Repository<BookModel>(context);
var authorRepo = new Repository<AuthorModel>(context);
var memberRepo = new Repository<MemberModel>(context);
var loanRepo = new Repository<LoanModel>(context);

// CRUD-сервіси
var bookService = new CrudServiceAsync<BookModel>(bookRepo, uow);
var authorService = new CrudServiceAsync<AuthorModel>(authorRepo, uow);
var memberService = new CrudServiceAsync<MemberModel>(memberRepo, uow);
var loanService = new CrudServiceAsync<LoanModel>(loanRepo, uow);

// ===== DEMO: створимо автора + книгу + читача (з профілем) + видачу =====

var author = new AuthorModel { FullName = "George Orwell" };
await authorService.CreateAsync(author);

var book = new BookModel { Title = "1984", Isbn = "978-0451524935", PublishedYear = 1949 };
await bookService.CreateAsync(book);

// many-to-many зв’язок через join
context.BookAuthors.Add(new BookAuthorModel { BookId = book.Id, AuthorId = author.Id });

var member = new MemberModel
{
    FirstName = "Anna",
    LastName = "Tikholaz",
    Email = "anna@example.com",
    Profile = new MemberProfileModel
    {
        Phone = "+380000000000",
        Address = "Ukraine"
    }
};
await memberService.CreateAsync(member);

// Loan
var loan = new LoanModel { MemberId = member.Id, BookId = book.Id };
await loanService.CreateAsync(loan);

await loanService.SaveAsync();

Console.WriteLine("=== CREATED ===");
Console.WriteLine($"Author: {author.FullName} ({author.Id})");
Console.WriteLine($"Book: {book.Title} ({book.Id})");
Console.WriteLine($"Member: {member.FirstName} {member.LastName} ({member.Id})");
Console.WriteLine($"Loan: {loan.Id} member={loan.MemberId} book={loan.BookId}");
Console.WriteLine($"DB path: {dbPath}");

// ReadAll приклад
var allBooks = await bookService.ReadAllAsync();
Console.WriteLine("\n=== BOOKS IN DB ===");
foreach (var b in allBooks)
    Console.WriteLine($"{b.Title} | {b.Isbn} | {b.PublishedYear}");
