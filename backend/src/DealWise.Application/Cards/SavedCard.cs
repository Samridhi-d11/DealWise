namespace DealWise.Application.Cards;

public sealed record SavedCard(Guid PublicId, string IssuerCode, string ProductCode,
    string? NetworkCode, string? Nickname);
