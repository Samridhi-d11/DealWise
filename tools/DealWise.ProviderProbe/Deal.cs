using System.Text.Json;
using System.Text.RegularExpressions;

namespace DealWise.ProviderProbe;

internal sealed record Deal(string Title, string Merchant, decimal? Price, string? Url,
    string? Rating, string? Reviews, string? Delivery, bool HasDetails)
{
    public static Deal? ReadOrganic(JsonElement item)
    {
        var link = SafeLink(Field(item, "link"));
        if (link == null) return null;
        var store = RetailerScope.NameFor(new Uri(link));
        if (store == null) return null;
        decimal? price = null;
        if (item.TryGetProperty("rich_snippet", out var rich) && rich.ValueKind == JsonValueKind.Object &&
            rich.TryGetProperty("top", out var top) && top.ValueKind == JsonValueKind.Object &&
            top.TryGetProperty("detected_extensions", out var ext) && ext.ValueKind == JsonValueKind.Object)
        {
            var currency = Field(ext, "currency");
            if ((currency is "₹" or "INR") && ext.TryGetProperty("price", out var value) &&
                value.ValueKind == JsonValueKind.Number && value.TryGetDecimal(out var amount) && amount > 0)
                price = amount;
        }
        return new Deal(Field(item, "title") ?? "(missing title)", store, price, link,
            null, null, null, false);
    }

    public static Deal Read(JsonElement item)
    {
        var currency = Field(item, "price");
        decimal? price = currency is not null &&
            Regex.IsMatch(currency, @"^(₹|INR\s|Rs\.?\s)", RegexOptions.IgnoreCase) &&
            item.TryGetProperty("extracted_price", out var number) &&
            number.ValueKind == JsonValueKind.Number && number.TryGetDecimal(out var amount) && amount > 0
                ? amount : null;
        return new Deal(Field(item, "title") ?? "(missing title)", Field(item, "source") ?? "(unknown)",
            price, SafeLink(Field(item, "link")) ?? SafeLink(Field(item, "product_link")),
            Field(item, "rating"), Field(item, "reviews"), Field(item, "delivery"),
            Field(item, "immersive_product_page_token") is not null);
    }

    internal static string? Field(JsonElement item, string name)
    {
        if (item.ValueKind != JsonValueKind.Object || !item.TryGetProperty(name, out var value) ||
            value.ValueKind is not (JsonValueKind.String or JsonValueKind.Number)) return null;
        var text = Regex.Replace(value.ToString(), @"[\p{C}\s]+", " ").Trim();
        return text.Length == 0 ? null : text;
    }

    private static string? SafeLink(string? value)
    {
        if (!Uri.TryCreate(value, UriKind.Absolute, out var url) || url.Scheme != "https" ||
            url.UserInfo.Length > 0 || !url.IsDefaultPort || url.HostNameType != UriHostNameType.Dns)
            return null;

        if (!RetailerScope.IsRetailerLink(url)) return null;
        return url.GetLeftPart(UriPartial.Path);
    }
}
