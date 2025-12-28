namespace Library.Infrastructure.Models;

public class BookAuthorModel
{
    public Guid BookId { get; set; }
    public BookModel Book { get; set; } = default!;

    public Guid AuthorId { get; set; }
    public AuthorModel Author { get; set; } = default!;
}
