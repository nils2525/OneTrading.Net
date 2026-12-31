using CryptoExchange.Net.Converters.SystemTextJson;
using System.Text.Json.Serialization;

namespace OneTrading.Net.Objects.Socket;

/// <summary>
/// Carries both sequence counters for a full book snapshot or an incremental update.
/// </summary>
[SerializationModel]
public sealed record OneTradingDepth
{
    /// <summary>
    /// [<c>channel_name</c>] Identifies the book channel.
    /// </summary>
    [JsonPropertyName("channel_name")]
    public required string Channel { get; init; }

    /// <summary>
    /// [<c>type</c>] Distinguishes snapshots from updates.
    /// </summary>
    [JsonPropertyName("type")]
    public required string Type { get; init; }

    /// <summary>
    /// [<c>instrument_code</c>] Gets the market code.
    /// </summary>
    [JsonPropertyName("instrument_code")]
    public required string Symbol { get; init; }

    /// <summary>
    /// [<c>time</c>] Gets the snapshot or update time in UTC.
    /// </summary>
    [JsonPropertyName("time")]
    public required DateTime Timestamp { get; init; }

    /// <summary>
    /// [<c>unum_bids</c>] Gets the bid revision.
    /// </summary>
    [JsonPropertyName("unum_bids")]
    public required long BidSequence { get; init; }

    /// <summary>
    /// [<c>unum_asks</c>] Gets the ask revision.
    /// </summary>
    [JsonPropertyName("unum_asks")]
    public required long AskSequence { get; init; }

    /// <summary>
    /// [<c>bids</c>] Gets all bids on a snapshot.
    /// </summary>
    [JsonPropertyName("bids")]
    public OneTradingLevel[]? Bids { get; init; }

    /// <summary>
    /// [<c>asks</c>] Gets all asks on a snapshot.
    /// </summary>
    [JsonPropertyName("asks")]
    public OneTradingLevel[]? Asks { get; init; }

    /// <summary>
    /// [<c>changes</c>] Gets the changes to apply in order.
    /// </summary>
    [JsonPropertyName("changes")]
    public OneTradingChange[]? Changes { get; init; }
}
