using DealWise.Domain.Shared;

namespace DealWise.Domain.Products;

public sealed class MerchantDomain(long merchantId, string hostname, string pathPrefix) : BaseEntity
{
    public long MerchantId { get; private set; } = merchantId;
    public string Hostname { get; private set; } = hostname;
    public string PathPrefix { get; private set; } = pathPrefix;
}
