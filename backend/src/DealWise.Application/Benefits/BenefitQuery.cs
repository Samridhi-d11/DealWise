using System.ComponentModel.DataAnnotations;
using DealWise.Application.Validation;

namespace DealWise.Application.Benefits;

public sealed record BenefitQuery(
    [Required, MaxLength(64)] string Merchant,
    [Rupees(1, 10_000_000)] decimal Amount);
