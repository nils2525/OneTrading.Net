using CryptoExchange.Net.Converters.SystemTextJson;
using OneTrading.Net.Enums;
using System.Text.Json.Serialization;

namespace OneTrading.Net.Objects.Models;

/// <summary>
/// Describes a single account execution in base units.
/// </summary>
[SerializationModel]
public sealed record OneTradingFill
{
    /// <summary>
    /// [<c>trade_id</c>] Identifies the execution.
    /// </summary>
    [JsonPropertyName("trade_id")]
    public required string TradeId { get; init; }

    /// <summary>
    /// [<c>order_id</c>] Identifies the matched order.
    /// </summary>
    [JsonPropertyName("order_id")]
    public required string OrderId { get; init; }

    /// <summary>
    /// [<c>account_id</c>] Identifies the account.
    /// </summary>
    [JsonPropertyName("account_id")]
    public required string AccountId { get; init; }

    /// <summary>
    /// [<c>instrument_code</c>] Gets the instrument code.
    /// </summary>
    [JsonPropertyName("instrument_code")]
    public required string Symbol { get; init; }

    /// <summary>
    /// [<c>side</c>] Gets the user's order direction.
    /// </summary>
    [JsonPropertyName("side")]
    public string RawSide { get; init; } = null!;

    /// <summary>
    /// Gets the typed direction for known sides. History importers can inspect <see cref="RawSide"/> before mapping.
    /// </summary>
    [JsonIgnore]
    public OneTradingOrderSide Side
    {
        get => RawSide switch
        {
            "BUY" => OneTradingOrderSide.Buy,
            "SELL" => OneTradingOrderSide.Sell,
            _ => throw new InvalidOperationException($"Unknown One Trading side '{RawSide}' on trade {TradeId}.")
        };
        init => RawSide = value switch
        {
            OneTradingOrderSide.Buy => "BUY",
            OneTradingOrderSide.Sell => "SELL",
            _ => throw new ArgumentOutOfRangeException(nameof(value))
        };
    }

    /// <summary>
    /// [<c>matched_as</c>] Gets the liquidity role.
    /// </summary>
    [JsonPropertyName("matched_as")]
    public required string Role { get; init; }

    /// <summary>
    /// [<c>amount</c>] Gets the legacy execution quantity.
    /// </summary>
    [JsonPropertyName("amount")]
    public decimal? Quantity { get; init; }

    /// <summary>
    /// [<c>filled_amount</c>] Gets this execution's base quantity.
    /// </summary>
    [JsonPropertyName("filled_amount")]
    public required decimal FilledQuantity { get; init; }

    /// <summary>
    /// [<c>filled_amount_position</c>] Gets the quantity allocated to the requested position.
    /// </summary>
    [JsonPropertyName("filled_amount_position")]
    public decimal? PositionQuantity { get; init; }

    /// <summary>
    /// [<c>price</c>] Gets the matching price.
    /// </summary>
    [JsonPropertyName("price")]
    public required decimal Price { get; init; }

    /// <summary>
    /// [<c>time</c>] Gets the execution time in UTC.
    /// </summary>
    [JsonPropertyName("time")]
    public required DateTime Timestamp { get; init; }

    /// <summary>
    /// [<c>time_nanos</c>] Gets the exact nanosecond execution time.
    /// </summary>
    [JsonPropertyName("time_nanos")]
    public string? TimeNanos { get; init; }

    /// <summary>
    /// [<c>sequence</c>] Gets the exchange sequence.
    /// </summary>
    [JsonPropertyName("sequence")]
    public string? Sequence { get; init; }

    /// <summary>
    /// [<c>position_id</c>] Gets the associated futures position.
    /// </summary>
    [JsonPropertyName("position_id")]
    public string? PositionId { get; init; }

    /// <summary>
    /// [<c>prev_position_id</c>] Identifies a position closed by a flip.
    /// </summary>
    [JsonPropertyName("prev_position_id")]
    public string? PreviousPositionId { get; init; }

    /// <summary>
    /// [<c>open_position_amount</c>] Gets the post-execution position amount.
    /// </summary>
    [JsonPropertyName("open_position_amount")]
    public decimal? OpenPosition { get; init; }

    /// <summary>
    /// [<c>order_type</c>] Indicates how the order was submitted.
    /// </summary>
    [JsonPropertyName("order_type")]
    public string? Origin { get; init; }

    /// <summary>
    /// [<c>time_in_force</c>] Gets the order instruction when available.
    /// </summary>
    [JsonPropertyName("time_in_force")]
    public string? TimeInForce { get; init; }

    /// <summary>
    /// [<c>liquidation</c>] Identifies liquidation trades when present.
    /// </summary>
    [JsonPropertyName("liquidation")]
    public bool? Liquidation { get; init; }
}
