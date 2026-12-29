using CryptoExchange.Net.Converters.SystemTextJson;
using System.Text.Json.Serialization;

namespace OneTrading.Net.Objects.Models;

/// <summary>
/// Lists the maximum position notional in the quote asset for each customer segment.
/// </summary>
[SerializationModel]
public sealed record OneTradingPositionLimits
{
    /// <summary>
    /// [<c>RETAIL</c>] Gets the retail position limit.
    /// </summary>
    [JsonPropertyName("RETAIL")]
    public required decimal Retail { get; init; }

    /// <summary>
    /// [<c>INSTITUTIONAL</c>] Gets the institutional position limit.
    /// </summary>
    [JsonPropertyName("INSTITUTIONAL")]
    public required decimal Institutional { get; init; }

    /// <summary>
    /// [<c>MARKET_MAKER</c>] Gets the market maker position limit.
    /// </summary>
    [JsonPropertyName("MARKET_MAKER")]
    public required decimal MarketMaker { get; init; }
}
