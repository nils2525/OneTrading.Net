using System.Text.Json.Serialization;

namespace OneTrading.Net.Objects.Socket;

/// <summary>
/// Represents a single channel confirmation or an error. Subscription rejections have no type field.
/// </summary>
/// <param name="Type">[<c>type</c>] The response type, if present.</param>
/// <param name="Channels">[<c>channels</c>] The newly subscribed channel.</param>
/// <param name="Channel">[<c>channel_name</c>] The channel left or rejected.</param>
/// <param name="Timestamp">[<c>time</c>] The confirmation time, in UTC.</param>
/// <param name="Error">[<c>error</c>] The native rejection code.</param>
/// <param name="InvalidInstruments">[<c>invalid_instruments</c>] Unknown or unsupported instrument codes.</param>
internal sealed record OneTradingSocketResponse(
    [property: JsonPropertyName("type")] string? Type,
    [property: JsonPropertyName("channels")] OneTradingSocketChannel[]? Channels,
    [property: JsonPropertyName("channel_name")] string? Channel,
    [property: JsonPropertyName("time")] DateTime? Timestamp,
    [property: JsonPropertyName("error")] string? Error,
    [property: JsonPropertyName("invalid_instruments")] string[]? InvalidInstruments);
