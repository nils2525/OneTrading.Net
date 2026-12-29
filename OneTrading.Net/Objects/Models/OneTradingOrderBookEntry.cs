using CryptoExchange.Net.Converters.SystemTextJson;
using System.Text.Json.Serialization;

namespace OneTrading.Net.Objects.Models;

/// <summary>
/// Describes the orders available at one price level.
/// </summary>
[SerializationModel]
public sealed record OneTradingOrderBookEntry
{
    /// <summary>
    /// [<c>price</c>] Gets the price of this level.
    /// </summary>
    [JsonPropertyName("price")]
    public required decimal Price { get; init; }

    /// <summary>
    /// [<c>amount</c>] Gets the available amount at this level.
    /// </summary>
    [JsonPropertyName("amount")]
    public required decimal Amount { get; init; }
}
