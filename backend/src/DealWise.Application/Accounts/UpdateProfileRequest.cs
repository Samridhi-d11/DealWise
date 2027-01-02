using System.Text.Json.Serialization;

namespace DealWise.Application.Accounts;

[JsonUnmappedMemberHandling(JsonUnmappedMemberHandling.Disallow)]
public sealed class UpdateProfileRequest
{
    public string? FullName { get; init; }
    public string? Mobile { get; init; }
}
