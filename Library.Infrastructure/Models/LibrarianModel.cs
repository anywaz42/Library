namespace Library.Infrastructure.Models;

public class LibrarianModel : PersonModel
{
    public string EmployeeCode { get; set; } = default!;
    public DateTime HiredAt { get; set; } = DateTime.UtcNow;
}
