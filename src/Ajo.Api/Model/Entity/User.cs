namespace Ajo.Api.Model.Entity;

public class User : BaseEntity
{
    public string Email { get; set; } = string.Empty;
    public string? PasswordHash { get; set; }
    public string? GoogleSub { get; set; }
}