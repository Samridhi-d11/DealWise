using DealWise.Domain.Products;

namespace DealWise.Application.Search;

public interface IProductCatalog
{
    Task<Store[]> StoresAsync(CancellationToken token);
    Task<Guid> RecordAsync(ProductText product, VariantAttributes attributes, PriceSnapshot snapshot,
        CancellationToken token);
}
