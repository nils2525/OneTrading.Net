using CryptoExchange.Net.Converters.SystemTextJson;
using System.Text.Json.Serialization;

namespace OneTrading.Net.Objects.Models;

/// <summary>
/// Represents the requested levels from an order book snapshot.
/// </summary>
[SerializationModel]
public sealed record OneTradingOrderBook
{
    /// <summary>
    /// [<c>instrument_code</c>] Gets the native instrument code.
    /// </summary>
    [JsonPropertyName("instrument_code")]
    public required string Symbol { get; init; }

    /// <summary>
    /// [<c>time</c>] Gets the rounded snapshot time in Unix nanoseconds.
    /// </summary>
    [JsonPropertyName("time")]
    public required long Time { get; init; }

    /// <summary>
    /// [<c>bids</c>] Gets the bids in descending price order.
    /// </summary>
    [JsonPropertyName("bids")]
    public required OneTradingOrderBookEntry[] Bids { get; init; }

    /// <summary>
    /// [<c>asks</c>] Gets the asks in ascending price order.
    /// </summary>
    [JsonPropertyName("asks")]
    public required OneTradingOrderBookEntry[] Asks { get; init; }

    /// <summary>
    /// [<c>unum_bids</c>] Gets the native bid-side counter when present.
    /// </summary>
    [JsonPropertyName("unum_bids")]
    public long? BidCounter { get; init; }

    /// <summary>
    /// [<c>unum_asks</c>] Gets the native ask-side counter when present.
    /// </summary>
    [JsonPropertyName("unum_asks")]
    public long? AskCounter { get; init; }
}
