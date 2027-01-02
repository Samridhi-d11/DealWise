using DealWise.Domain.Shared;

namespace DealWise.Domain.Cards;

public sealed class CardNetwork(string code, string name) : AuditableEntity
{
    public string Code { get; private set; } = code;
    public string Name { get; private set; } = name;
    public bool IsActive { get; private set; } = true;
}
