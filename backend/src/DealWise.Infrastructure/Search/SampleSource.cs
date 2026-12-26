using DealWise.Application.Search;
using DealWise.Domain.Products;

namespace DealWise.Infrastructure.Search;

// Invented brands and prices for trying the app without provider keys. Development only.
public sealed class SampleSource : IProductSource
{
    private sealed record Item(string Store, string Title, decimal? Price, decimal? Delivery, Availability Stock,
        decimal? Rating = null, int Ratings = 0);

    private static readonly Item[] Items =
    [
        new("AMAZON", "Aster N5 5G (Mint, 12 GB RAM, 256 GB Storage)", 42999, 0, Availability.InStock, 4.2m, 1840),
        new("FLIPKART", "Aster N5 5G (Mint, 256 GB) (12 GB RAM)", 41999, 49, Availability.InStock, 4.4m, 5210),
        new("CROMA", "Aster N5 5G 12GB RAM 256GB Mint", 43490, 0, Availability.InStock, 4.8m, 6),
        new("RELIANCE_DIGITAL", "Aster N5 5G 256 GB, 12 GB RAM, Mint", 42490, null, Availability.Unknown),
        new("VIJAY_SALES", "Aster N5 5G (12GB RAM, 256GB, Mint)", 40999, 0, Availability.OutOfStock),
        new("TATA_CLIQ", "Aster N5 5G Mint", 41499, 0, Availability.InStock),
        new("AMAZON", "Aster N5 5G (Mint, 12 GB RAM, 128 GB Storage)", 37999, 0, Availability.InStock),
        new("FLIPKART", "Aster N5 5G (Mint, 128 GB) (12 GB RAM)", 36999, 49, Availability.InStock),
        new("AMAZON", "Aster N5 Pro 5G (Mint, 12 GB RAM, 256 GB Storage)", 57999, 0, Availability.InStock),
        new("AMAZON", "Back Cover for Aster N5 Mint", 299, 40, Availability.InStock),
        new("AMAZON", "Orbit X2 5G (Mint, 12 GB RAM, 256 GB Storage)", 39999, 0, Availability.InStock),
        new("CROMA", "Orbit X2 5G 12GB RAM 256GB Mint", 38990, 99, Availability.InStock, 4.1m, 320),
        new("FLIPKART", "Lumo Z1 5G (Mint, 256 GB) (12 GB RAM)", 44999, 0, Availability.InStock),
        new("AMAZON", "Stride Dash Running Shoes UK 9", 3499, 0, Availability.InStock),
        new("FLIPKART", "Stride Dash Running Shoes For Men - UK 9", 3299, 40, Availability.InStock),
        new("MYNTRA", "Stride Dash Running Shoes UK 9", 3399, 0, Availability.InStock, 4.3m, 910),
        new("AMAZON", "Tempo Glide Running Shoes UK 9", 3199, 0, Availability.InStock, 4.0m, 275),
        new("AMAZON", "Stride Dash Running Shoes UK 8", 3499, 0, Availability.InStock),
        new("NYKAA", "Dewleaf Niacinamide Serum 30 ml", 549, 0, Availability.InStock),
        new("AMAZON", "Dewleaf Niacinamide Serum, 30 ml", 529, 40, Availability.InStock),
        new("AMAZON", "Dewleaf Niacinamide Serum 30 ml Pack of 2", 999, 0, Availability.InStock),
        new("AMAZON", "Screen Guard for Aster N5 5G Mint 12GB RAM 256GB", 299, 0, Availability.InStock),
        new("AMAZON", "Pebble Buds 2 Black", 1999, null, Availability.InStock),
        new("CROMA", "Pebble Buds 2 Black", 1899, null, Availability.InStock)
    ];

    public const string Name = "SAMPLE";

    public string Code => Name;
    public bool IsSample => true;

    public Task<FoundListing[]> SearchAsync(string query, IReadOnlyList<Store> stores, CancellationToken token)
    {
        var wanted = ProductText.Parse(query).Model;
        var known = stores.ToDictionary(s => s.Code);
        return Task.FromResult(Items.Select((item, index) => (item, index)).Where(x => known.ContainsKey(x.item.Store))
            .Where(x => wanted.All(word => ProductText.Parse(x.item.Title).Model.Contains(word)))
            .Select(x => new FoundListing(Link(known[x.item.Store], x.index), x.item.Title, x.item.Price,
                x.item.Delivery, x.item.Stock,
                x.item.Rating is { } rating ? new FoundRating(rating, x.item.Ratings) : null)).ToArray());
    }

    private static StoreLink Link(Store store, int index) =>
        new(store, $"https://{store.Hostname}/sample/{index}", $"/sample/{index}", string.Empty);
}
