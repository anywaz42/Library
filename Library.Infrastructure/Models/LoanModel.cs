namespace Library.Infrastructure.Models;

public class LoanModel
{
    public Guid Id { get; set; } = Guid.NewGuid();

    public Guid MemberId { get; set; }
    public MemberModel Member { get; set; } = default!;

    public Guid BookId { get; set; }
    public BookModel Book { get; set; } = default!;

    public DateTime LoanedAt { get; set; } = DateTime.UtcNow;
    public DateTime DueAt { get; set; } = DateTime.UtcNow.AddDays(14);
    public DateTime? ReturnedAt { get; set; }
}
