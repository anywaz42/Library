namespace Library.Infrastructure.Models;

public class MemberModel : PersonModel
{
    public DateTime RegisteredAt { get; set; } = DateTime.UtcNow;

    // 1-to-1
    public MemberProfileModel? Profile { get; set; }

    // 1-to-many
    public ICollection<LoanModel> Loans { get; set; } = new List<LoanModel>();
}
