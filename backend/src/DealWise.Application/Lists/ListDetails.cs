namespace DealWise.Application.Lists;

public sealed record ListSummary(Guid Id, string Name, decimal? Budget, int Items);

public sealed record ListItem(Guid VariantId, string Product, string Variant, int Quantity);

public sealed record ListDetails(Guid Id, string Name, decimal? Budget, ListItem[] Items);

public enum ListResult
{
    Saved,
    Missing,
    UnknownProduct,
    Duplicate,
    Full
}
