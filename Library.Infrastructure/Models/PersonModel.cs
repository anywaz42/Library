namespace Library.Infrastructure.Models;

public abstract class PersonModel
{
    public Guid Id { get; set; } = Guid.NewGuid();

    public string FirstName { get; set; } = default!;
    public string LastName { get; set; } = default!;

    public string Email { get; set; } = default!;
}
