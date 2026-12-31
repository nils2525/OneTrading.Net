using CryptoExchange.Net.Converters.SystemTextJson;
using System.Text.Json.Serialization;

namespace OneTrading.Net.Objects.Models;

/// <summary>
/// Reports the latest preliminary funding rate of an active market.
/// </summary>
[SerializationModel]
public sealed record OneTradingFundingRate
{
    /// <summary>
    /// [<c>instrument_code</c>] Gets the instrument code.
    /// </summary>
    [JsonPropertyName("instrument_code")]
    public required string Symbol { get; init; }

    /// <summary>
    /// [<c>funding_rate</c>] Gets the signed rate as a fraction of position value.
    /// </summary>
    [JsonPropertyName("funding_rate")]
    public required decimal Rate { get; init; }

    /// <summary>
    /// [<c>mark_price</c>] Gets the reference mark price.
    /// </summary>
    [JsonPropertyName("mark_price")]
    public required decimal MarkPrice { get; init; }

    /// <summary>
    /// [<c>time</c>] Gets the legacy timestamp in Unix milliseconds.
    /// </summary>
    [JsonPropertyName("time")]
    public required long Time { get; init; }

    /// <summary>
    /// [<c>timestamp</c>] Gets the observation time in UTC.
    /// </summary>
    [JsonPropertyName("timestamp")]
    public required DateTime Timestamp { get; init; }
}
