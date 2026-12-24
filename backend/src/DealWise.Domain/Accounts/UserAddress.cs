using DealWise.Domain.Shared;

namespace DealWise.Domain.Accounts;

public sealed class UserAddress : AuditableEntity
{
    private UserAddress() { }

    public UserAddress(long userId, AddressDetails details, bool primary = false)
    {
        UserId = userId;
        UpdateDetails(details);
        IsDefault = primary;
    }

    public Guid PublicId { get; private set; } = Guid.NewGuid();
    public long UserId { get; private set; }
    public AddressType AddressType { get; private set; }
    public string? CustomLabel { get; private set; }
    public string AddressLine1 { get; private set; } = null!;
    public string? AddressLine2 { get; private set; }
    public string? AddressLine3 { get; private set; }
    public string? AddressLine4 { get; private set; }
    public string City { get; private set; } = null!;
    public string? District { get; private set; }
    public string State { get; private set; } = null!;
    public string PostalCode { get; private set; } = null!;
    public bool IsDefault { get; private set; }

    public void UpdateDetails(AddressDetails value)
    {
        AddressType = value.AddressType;
        CustomLabel = AddressType == AddressType.Other ? AddressNormalizer.Label(value.CustomLabel) : null;
        AddressLine1 = value.AddressLine1.Trim();
        AddressLine2 = Optional(value.AddressLine2);
        AddressLine3 = Optional(value.AddressLine3);
        AddressLine4 = Optional(value.AddressLine4);
        City = value.City.Trim();
        District = Optional(value.District);
        State = value.State.Trim();
        PostalCode = value.PostalCode;
    }

    public void SetAsDefault() => IsDefault = true;
    public void RemoveDefault() => IsDefault = false;

    private static string? Optional(string? value) => string.IsNullOrWhiteSpace(value) ? null : value.Trim();
}
