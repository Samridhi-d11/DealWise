namespace DealWise.Application.Cards;

public sealed record ProductOption(string IssuerCode, string Issuer, string ProductCode,
    string Name, string Type, string[] Networks);
