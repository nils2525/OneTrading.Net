using CryptoExchange.Net.Converters.SystemTextJson;
using System.Text.Json.Serialization;

namespace OneTrading.Net.Objects.Models;

/// <summary>
/// Represents the current best prices and quantities. A missing side has zero price and quantity.
/// </summary>
[SerializationModel]
public sealed record OneTradingBookTicker
{
    /// <summary>
    /// [<c>best_bid</c>] Gets the highest buy price.
    /// </summary>
    [JsonPropertyName("best_bid")]
    public required decimal BestBidPrice { get; init; }

    /// <summary>
    /// [<c>bid_amount</c>] Gets the quantity at the best bid.
    /// </summary>
    [JsonPropertyName("bid_amount")]
    public required decimal BestBidQuantity { get; init; }

    /// <summary>
    /// [<c>best_ask</c>] Gets the lowest sell price.
    /// </summary>
    [JsonPropertyName("best_ask")]
    public required decimal BestAskPrice { get; init; }

    /// <summary>
    /// [<c>ask_amount</c>] Gets the quantity at the best ask.
    /// </summary>
    [JsonPropertyName("ask_amount")]
    public required decimal BestAskQuantity { get; init; }
}
