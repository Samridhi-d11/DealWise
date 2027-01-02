namespace DealWise.Application.PostalCodes;

public sealed record PostalCodeResult(string PostalCode, string? State, string? District, string[] Suggestions);
