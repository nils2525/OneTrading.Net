using CryptoExchange.Net.Converters;
using CryptoExchange.Net.Converters.SystemTextJson;
using CryptoExchange.Net.Interfaces;
using OneTrading.Net.Enums;
using System.Text.Json.Serialization;

namespace OneTrading.Net.Objects.Socket;

/// <summary>
/// Describes one incremental order book change in base units.
/// </summary>
[JsonConverter(typeof(ArrayConverter<OneTradingChange>))]
[SerializationModel]
public sealed record OneTradingChange : ISymbolOrderBookEntry
{
    /// <summary>
    /// [<c>0</c>] Identifies the side of the book to update.
    /// </summary>
    [ArrayProperty(0)]
    public OneTradingOrderSide Side { get; set; }

    /// <summary>
    /// [<c>1</c>] Gets the price of this level.
    /// </summary>
    [ArrayProperty(1)]
    public decimal Price { get; set; }

    /// <summary>
    /// [<c>2</c>] Gets the new quantity, with zero deleting the level.
    /// </summary>
    [ArrayProperty(2)]
    public decimal Quantity { get; set; }
}
