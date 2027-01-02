using System.ComponentModel.DataAnnotations;

namespace DealWise.Application.Memberships;

public sealed record AddMembership([Required, MaxLength(64)] string MerchantCode,
    [Required, MaxLength(64)] string PlanCode, DateOnly? ExpiresOn);
