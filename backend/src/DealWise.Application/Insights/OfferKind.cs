using System.Text.Json.Serialization;

namespace DealWise.Application.Insights;

[JsonConverter(typeof(JsonStringEnumConverter<OfferKind>))]
public enum OfferKind { Coupon, Bank, Promotion }
