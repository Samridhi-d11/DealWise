using DealWise.Domain.Products;

namespace DealWise.Application.Search;

public interface IProductCatalog
{
    Task<Store[]> StoresAsync(CancellationToken token);
    // The variant when an earlier search saved it. Null when none did.
    Task<Guid?> FindAsync(ProductText product, VariantAttributes attributes, CancellationToken token);
    Task<Guid> RecordAsync(ProductText product, VariantAttributes attributes, PriceSnapshot snapshot,
        CancellationToken token);
}
