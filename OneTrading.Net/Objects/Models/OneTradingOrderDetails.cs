using CryptoExchange.Net.Converters.SystemTextJson;
using System.Text.Json.Serialization;

namespace OneTrading.Net.Objects.Models;

/// <summary>
/// Pairs the order with its optional execution history.
/// </summary>
[SerializationModel]
public sealed record OneTradingOrderDetails
{
    /// <summary>
    /// [<c>order</c>] Gets the current order state.
    /// </summary>
    [JsonPropertyName("order")]
    public required OneTradingOrder Order { get; init; }

    /// <summary>
    /// [<c>trades</c>] Gets individual fills unless excluded by the request.
    /// </summary>
    [JsonPropertyName("trades")]
    public OneTradingExecution[]? Trades { get; init; }
}
