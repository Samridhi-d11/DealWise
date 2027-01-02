using System.Text.Json.Serialization;

namespace DealWise.Application.Addresses;

[JsonUnmappedMemberHandling(JsonUnmappedMemberHandling.Disallow)]
public sealed record CreateAddressRequest : UpdateAddressRequest
{
    public bool MakeDefault { get; init; }
}
