namespace Library.Infrastructure.Models;

public class BookModel
{
    public Guid Id { get; set; } = Guid.NewGuid();

    public string Title { get; set; } = default!;
    public string Isbn { get; set; } = default!;
    public int PublishedYear { get; set; }

    // 1-to-many (книга має багато видач)
    public ICollection<LoanModel> Loans { get; set; } = new List<LoanModel>();

    // many-to-many через join-таблицю
    public ICollection<BookAuthorModel> BookAuthors { get; set; } = new List<BookAuthorModel>();
}
