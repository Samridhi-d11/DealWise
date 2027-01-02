using System.Text.Json.Serialization;

namespace DealWise.Application.Memberships;

public sealed record UpdateMembership([property: JsonRequired] DateOnly? ExpiresOn);
