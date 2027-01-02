using DealWise.Domain.Shared;

namespace DealWise.Domain.Cards;

public sealed class Bank(string code, string name, string? logoUrl) : AuditableEntity
{
    public string Code { get; private set; } = code;
    public string Name { get; private set; } = name;
    public string? LogoUrl { get; private set; } = logoUrl;
    public bool IsActive { get; private set; } = true;
}
