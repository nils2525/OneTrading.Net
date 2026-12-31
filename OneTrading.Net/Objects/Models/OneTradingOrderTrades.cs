using CryptoExchange.Net.Converters.SystemTextJson;
using System.Text.Json.Serialization;

namespace OneTrading.Net.Objects.Models;

/// <summary>
/// Lists the individual fills of an order from oldest to newest.
/// </summary>
[SerializationModel]
public sealed record OneTradingOrderTrades
{
    /// <summary>
    /// [<c>trade_history</c>] Gets the execution history.
    /// </summary>
    [JsonPropertyName("trade_history")]
    public required OneTradingExecution[] Trades { get; init; }
}
