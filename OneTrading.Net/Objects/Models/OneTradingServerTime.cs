using CryptoExchange.Net.Converters.SystemTextJson;
using System.Text.Json.Serialization;

namespace OneTrading.Net.Objects.Models;

/// <summary>
/// Represents the exchange clock in UTC.
/// </summary>
[SerializationModel]
public sealed record OneTradingServerTime
{
    /// <summary>
    /// [<c>iso</c>] Gets the server time in UTC.
    /// </summary>
    [JsonPropertyName("iso")]
    public required DateTime Time { get; init; }

    /// <summary>
    /// [<c>epoch_millis</c>] Gets the server time in Unix milliseconds.
    /// </summary>
    [JsonPropertyName("epoch_millis")]
    public required long EpochMilliseconds { get; init; }
}
