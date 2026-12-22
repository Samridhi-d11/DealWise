using DealWise.Domain.Shared;

namespace DealWise.Domain.Memberships;

public sealed class Merchant(string code, string name, string websiteUrl) : AuditableEntity
{
    public string Code { get; private set; } = code;
    public string Name { get; private set; } = name;
    public string WebsiteUrl { get; private set; } = websiteUrl;
    public bool IsActive { get; private set; } = true;
}
