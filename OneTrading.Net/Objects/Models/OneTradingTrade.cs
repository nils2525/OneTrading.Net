using CryptoExchange.Net.Converters.SystemTextJson;
using System.Text.Json.Serialization;
using OneTrading.Net.Enums;

namespace OneTrading.Net.Objects.Models;

/// <summary>
/// Represents a single execution in a price tick or its opening history.
/// </summary>
[SerializationModel]
public sealed record OneTradingTrade
{
    /// <summary>
    /// [<c>instrument_code</c>] Gets the instrument that traded.
    /// </summary>
    [JsonPropertyName("instrument_code")]
    public required string Symbol { get; init; }

    /// <summary>
    /// [<c>time</c>] Gets the execution time in UTC, converted from Unix nanoseconds.
    /// </summary>
    [JsonPropertyName("time")]
    public required DateTime Timestamp { get; init; }

    /// <summary>
    /// [<c>price</c>] Gets the execution price.
    /// </summary>
    [JsonPropertyName("price")]
    public required decimal Price { get; init; }

    /// <summary>
    /// [<c>amount</c>] Gets the quantity in base units.
    /// </summary>
    [JsonPropertyName("amount")]
    public required decimal Quantity { get; init; }

    /// <summary>
    /// [<c>volume</c>] Gets the traded value in quote units.
    /// </summary>
    [JsonPropertyName("volume")]
    public required decimal QuoteVolume { get; init; }

    /// <summary>
    /// [<c>best_bid</c>] Gets the best bid reported with this trade.
    /// </summary>
    [JsonPropertyName("best_bid")]
    public required decimal BestBidPrice { get; init; }

    /// <summary>
    /// [<c>best_ask</c>] Gets the best ask reported with this trade.
    /// </summary>
    [JsonPropertyName("best_ask")]
    public required decimal BestAskPrice { get; init; }

    /// <summary>
    /// [<c>taker_side</c>] Gets the side of the order that took liquidity.
    /// </summary>
    [JsonPropertyName("taker_side")]
    public required OneTradingOrderSide TakerSide { get; init; }

    /// <summary>
    /// [<c>type</c>] Gets the live event type, absent on historical entries.
    /// </summary>
    [JsonPropertyName("type")]
    public string? Type { get; init; }

    /// <summary>
    /// [<c>channel_name</c>] Gets the live channel, absent on historical entries.
    /// </summary>
    [JsonPropertyName("channel_name")]
    public string? Channel { get; init; }
}
