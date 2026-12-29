using OneTrading.Net.Objects.Models;
using System.Text.Json.Serialization;

namespace OneTrading.Net.Objects.Socket;

/// <summary>
/// Carries the opening price ticks, ordered oldest to newest for a single instrument.
/// </summary>
/// <param name="Type">[<c>type</c>] The history event type.</param>
/// <param name="Channel">[<c>channel_name</c>] The price ticks channel.</param>
/// <param name="Symbol">[<c>instrument_code</c>] The native instrument code.</param>
/// <param name="Timestamp">[<c>time</c>] The time the server sent this snapshot.</param>
/// <param name="History">[<c>history</c>] Up to 80 executions with their original times.</param>
internal sealed record OneTradingTradeHistory(
    [property: JsonPropertyName("type")] string Type,
    [property: JsonPropertyName("channel_name")] string Channel,
    [property: JsonPropertyName("instrument_code")] string Symbol,
    [property: JsonPropertyName("time")] DateTime Timestamp,
    [property: JsonPropertyName("history")] OneTradingTrade[] History);
