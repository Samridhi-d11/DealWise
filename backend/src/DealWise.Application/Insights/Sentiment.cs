using System.Text.Json.Serialization;

namespace DealWise.Application.Insights;

[JsonConverter(typeof(JsonStringEnumConverter<Sentiment>))]
public enum Sentiment { Positive, Mixed, Negative }
