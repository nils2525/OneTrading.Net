using CryptoExchange.Net.Converters.SystemTextJson;
using OneTrading.Net.Enums;
using System.Text.Json.Serialization;

namespace OneTrading.Net.Objects.Models;

/// <summary>
/// Reports the first event following a placement or cancellation request.
/// </summary>
[SerializationModel]
public sealed record OneTradingOrderAcknowledgement
{
    /// <summary>
    /// [<c>account_id</c>] Identifies the account.
    /// </summary>
    [JsonPropertyName("account_id")]
    public required string AccountId { get; init; }

    /// <summary>
    /// [<c>order_id</c>] Identifies the order.
    /// </summary>
    [JsonPropertyName("order_id")]
    public required string OrderId { get; init; }

    /// <summary>
    /// [<c>client_id</c>] Identifies the order on the client.
    /// </summary>
    [JsonPropertyName("client_id")]
    public required string ClientOrderId { get; init; }

    /// <summary>
    /// [<c>instrument_code</c>] Gets the instrument code.
    /// </summary>
    [JsonPropertyName("instrument_code")]
    public required string Symbol { get; init; }

    /// <summary>
    /// [<c>time</c>] Gets the event time in UTC.
    /// </summary>
    [JsonPropertyName("time")]
    public required DateTime Timestamp { get; init; }

    /// <summary>
    /// [<c>side</c>] Gets the order direction.
    /// </summary>
    [JsonPropertyName("side")]
    public required OneTradingOrderSide Side { get; init; }

    /// <summary>
    /// [<c>price</c>] Gets the limit price.
    /// </summary>
    [JsonPropertyName("price")]
    public required decimal Price { get; init; }

    /// <summary>
    /// [<c>amount</c>] Gets the ordered base quantity.
    /// </summary>
    [JsonPropertyName("amount")]
    public required decimal Quantity { get; init; }

    /// <summary>
    /// [<c>type</c>] Gets the order type.
    /// </summary>
    [JsonPropertyName("type")]
    public required string Type { get; init; }

    /// <summary>
    /// [<c>time_in_force</c>] Gets the instruction applied on placement.
    /// </summary>
    [JsonPropertyName("time_in_force")]
    public string? TimeInForce { get; init; }

    /// <summary>
    /// [<c>status</c>] Gets the first observed status, which may be a fill even on cancellation.
    /// </summary>
    [JsonPropertyName("status")]
    public required string Status { get; init; }
}
