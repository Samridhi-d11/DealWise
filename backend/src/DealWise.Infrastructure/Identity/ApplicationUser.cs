using Microsoft.AspNetCore.Identity;

namespace DealWise.Infrastructure.Identity;

public sealed class ApplicationUser : IdentityUser<long>
{
    public required string FullName { get; set; }
    public bool IsActive { get; set; } = true;
    public DateTime? LastLoginAt { get; set; }
    public DateTime CreatedAt { get; private set; }
    public DateTime? UpdatedAt { get; private set; }
}
