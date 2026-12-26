using System.ComponentModel.DataAnnotations;
using DealWise.Application.Validation;
using DealWise.Domain.Cards;

namespace DealWise.Application.Cards;

public sealed record CardInput(
    [Required, MaxLength(64)] string IssuerCode,
    [Required, MaxLength(64)] string ProductCode,
    [MaxLength(64)] string? NetworkCode,
    [MaxLength(UserCard.MaximumNicknameLength), RegularExpression(TextPatterns.Nickname)] string? Nickname);
