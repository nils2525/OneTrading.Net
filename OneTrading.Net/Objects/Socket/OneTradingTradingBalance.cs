using CryptoExchange.Net.Converters.SystemTextJson;
using System.Text.Json.Serialization;

namespace OneTrading.Net.Objects.Socket;

/// <summary>
/// Reports one absolute balance component on the trading channel.
/// </summary>
[SerializationModel]
public sealed record OneTradingTradingBalance
{
    /// <summary>
    /// [<c>c</c>] Gets the currency code.
    /// </summary>
    [JsonPropertyName("c")]
    public required string Asset { get; init; }

    /// <summary>
    /// [<c>a</c>] Gets the reported amount.
    /// </summary>
    [JsonPropertyName("a")]
    public required decimal Amount { get; init; }
}
