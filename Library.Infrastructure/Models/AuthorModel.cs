namespace Library.Infrastructure.Models;

public class AuthorModel
{
    public Guid Id { get; set; } = Guid.NewGuid();

    public string FullName { get; set; } = default!;

    // many-to-many через join-таблицю
    public ICollection<BookAuthorModel> BookAuthors { get; set; } = new List<BookAuthorModel>();
}
