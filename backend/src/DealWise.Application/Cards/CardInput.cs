using System.ComponentModel.DataAnnotations;

namespace DealWise.Application.Cards;

public sealed record CardInput(
    [Required, MaxLength(64)] string IssuerCode,
    [Required, MaxLength(64)] string ProductCode,
    [MaxLength(64)] string? NetworkCode,
    [MaxLength(80), RegularExpression(@"^[\p{L}\p{M} .'-]+$")] string? Nickname);
