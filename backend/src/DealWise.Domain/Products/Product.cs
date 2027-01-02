using DealWise.Domain.Shared;

namespace DealWise.Domain.Products;

public sealed class Product(string productKey, string name) : AuditableEntity
{
    public Guid PublicId { get; private set; } = Guid.NewGuid();
    public string ProductKey { get; private set; } = productKey;
    public string Name { get; private set; } = name;
}
