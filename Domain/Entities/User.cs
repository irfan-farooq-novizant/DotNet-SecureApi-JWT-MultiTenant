
public class User : TenantEntity
{
    public Guid Id { get; set; }
    public string Email { get; set; } = default!;
    public string PasswordHash { get; set; } = default!;
    // public string TenantId { get; set; } = default!;
}