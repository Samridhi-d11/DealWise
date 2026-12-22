using System.ComponentModel.DataAnnotations;

namespace DealWise.Application.Lists;

public sealed record ListInput([Required, MaxLength(80)] string Name, [Range(1, 10_000_000)] decimal? Budget);

public sealed record ItemInput(Guid VariantId, [Range(1, 10)] int Quantity);

public sealed record QuantityInput([Range(1, 10)] int Quantity);
