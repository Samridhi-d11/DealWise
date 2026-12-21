using Microsoft.AspNetCore.Identity;

namespace DealWise.Infrastructure.Identity;

public sealed class ApplicationRole : IdentityRole<long>
{
    public string? Description { get; set; }
}
