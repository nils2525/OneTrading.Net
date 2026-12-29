using System.Text.Json.Serialization;

namespace OneTrading.Net.Objects.Socket;

/// <summary>
/// Carries one instrument's book or mark price. Live book changes can omit the channel name.
/// </summary>
/// <param name="Type">[<c>type</c>] The event type.</param>
/// <param name="Channel">[<c>channel_name</c>] The source channel, when supplied.</param>
/// <param name="Symbol">[<c>instrument_code</c>] The native instrument code.</param>
/// <param name="Timestamp">[<c>time</c>] The event time in UTC.</param>
/// <param name="Data">[<c>data</c>] The latest values for the instrument.</param>
internal sealed record OneTradingSocketUpdate<T>(
    [property: JsonPropertyName("type")] string Type,
    [property: JsonPropertyName("channel_name")] string? Channel,
    [property: JsonPropertyName("instrument_code")] string Symbol,
    [property: JsonPropertyName("time")] DateTime Timestamp,
    [property: JsonPropertyName("data")] T Data);
