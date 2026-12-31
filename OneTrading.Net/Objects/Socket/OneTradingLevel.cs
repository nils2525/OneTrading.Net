using CryptoExchange.Net.Converters;
using CryptoExchange.Net.Converters.SystemTextJson;
using CryptoExchange.Net.Interfaces;
using System.Text.Json.Serialization;

namespace OneTrading.Net.Objects.Socket;

/// <summary>
/// Describes one snapshot level in base units.
/// </summary>
[JsonConverter(typeof(ArrayConverter<OneTradingLevel>))]
[SerializationModel]
public sealed record OneTradingLevel : ISymbolOrderBookEntry
{
    /// <summary>
    /// [<c>0</c>] Gets the price of this level.
    /// </summary>
    [ArrayProperty(0)]
    public decimal Price { get; set; }

    /// <summary>
    /// [<c>1</c>] Gets the new quantity, with zero deleting the level.
    /// </summary>
    [ArrayProperty(1)]
    public decimal Quantity { get; set; }
}
