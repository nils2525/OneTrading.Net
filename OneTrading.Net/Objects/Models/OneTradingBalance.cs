using CryptoExchange.Net.Converters.SystemTextJson;
using System.Text.Json.Serialization;

namespace OneTrading.Net.Objects.Models;

/// <summary>
/// Holds the available and locked amounts of a single currency.
/// </summary>
[SerializationModel]
public sealed record OneTradingBalance
{
    /// <summary>
    /// [<c>currency_code</c>] Identifies the currency.
    /// </summary>
    [JsonPropertyName("currency_code")]
    public required string Asset { get; init; }

    /// <summary>
    /// [<c>available</c>] Gets the spendable amount.
    /// </summary>
    [JsonPropertyName("available")]
    public required decimal Available { get; init; }

    /// <summary>
    /// [<c>locked</c>] Gets the reserved amount.
    /// </summary>
    [JsonPropertyName("locked")]
    public required decimal Locked { get; init; }

    /// <summary>
    /// [<c>time</c>] Gets the time of this balance in UTC.
    /// </summary>
    [JsonPropertyName("time")]
    public required DateTime Timestamp { get; init; }
}
