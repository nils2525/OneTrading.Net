using CryptoExchange.Net.Converters.SystemTextJson;
using System.Text.Json.Serialization;

namespace OneTrading.Net.Objects.Models;

/// <summary>
/// Represents the mark price and underlying index price of one futures instrument.
/// </summary>
[SerializationModel]
public sealed record OneTradingMarkPrice
{
    /// <summary>
    /// [<c>mark_price</c>] Gets the current mark price.
    /// </summary>
    [JsonPropertyName("mark_price")]
    public required decimal MarkPrice { get; init; }

    /// <summary>
    /// [<c>index_price</c>] Gets the underlying index price when the index is live.
    /// </summary>
    [JsonPropertyName("index_price")]
    public decimal? IndexPrice { get; init; }
}
