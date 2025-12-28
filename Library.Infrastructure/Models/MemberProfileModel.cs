namespace Library.Infrastructure.Models;

public class MemberProfileModel
{
    public Guid Id { get; set; } = Guid.NewGuid();

    public string Phone { get; set; } = default!;
    public string Address { get; set; } = default!;

    // FK + навігація (1-to-1)
    public Guid MemberId { get; set; }
    public MemberModel Member { get; set; } = default!;
}
