namespace DealWise.Application.Search;

public sealed record Store(long Id, string Code, string Name, string Hostname, string PathPrefix)
{
    public bool Owns(Uri url) =>
        (url.IdnHost == Hostname || url.IdnHost.EndsWith("." + Hostname, StringComparison.Ordinal))
        && url.AbsolutePath.StartsWith(PathPrefix, StringComparison.OrdinalIgnoreCase);
}
