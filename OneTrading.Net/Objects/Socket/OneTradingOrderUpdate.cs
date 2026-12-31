using CryptoExchange.Net.Converters.SystemTextJson;
using OneTrading.Net.Enums;
using System.Text.Json.Serialization;

namespace OneTrading.Net.Objects.Socket;

/// <summary>
/// Reports an account order event, including any execution and affected wallet amounts.
/// </summary>
[SerializationModel]
public sealed record OneTradingOrderUpdate
{
    /// <summary>
    /// [<c>channel_name</c>] Identifies the trading channel.
    /// </summary>
    [JsonPropertyName("channel_name")]
    public required string Channel { get; init; }

    /// <summary>
    /// [<c>type</c>] Gets the deprecated event discriminator.
    /// </summary>
    [JsonPropertyName("type")]
    public string? Type { get; init; }

    /// <summary>
    /// [<c>event</c>] Identifies an order event.
    /// </summary>
    [JsonPropertyName("event")]
    public required string Event { get; init; }

    /// <summary>
    /// [<c>status</c>] Gets the order state or rejection reason.
    /// </summary>
    [JsonPropertyName("status")]
    public required string Status { get; init; }

    /// <summary>
    /// [<c>order_book_sequence</c>] Gets the matching engine sequence.
    /// </summary>
    [JsonPropertyName("order_book_sequence")]
    public required long Sequence { get; init; }

    /// <summary>
    /// [<c>side</c>] Gets the account's order direction.
    /// </summary>
    [JsonPropertyName("side")]
    public required OneTradingOrderSide Side { get; init; }

    /// <summary>
    /// [<c>amount</c>] Gets the total ordered quantity.
    /// </summary>
    [JsonPropertyName("amount")]
    public required decimal Quantity { get; init; }

    /// <summary>
    /// [<c>price</c>] Gets the limit price when reported.
    /// </summary>
    [JsonPropertyName("price")]
    public decimal? Price { get; init; }

    /// <summary>
    /// [<c>instrument_code</c>] Gets the instrument code.
    /// </summary>
    [JsonPropertyName("instrument_code")]
    public required string Symbol { get; init; }

    /// <summary>
    /// [<c>tif</c>] Gets the time in force.
    /// </summary>
    [JsonPropertyName("tif")]
    public string? TimeInForce { get; init; }

    /// <summary>
    /// [<c>client_id</c>] Gets the client identifier.
    /// </summary>
    [JsonPropertyName("client_id")]
    public required string ClientOrderId { get; init; }

    /// <summary>
    /// [<c>order_id</c>] Gets the exchange order identifier.
    /// </summary>
    [JsonPropertyName("order_id")]
    public required string OrderId { get; init; }

    /// <summary>
    /// [<c>time</c>] Gets the event time in UTC.
    /// </summary>
    [JsonPropertyName("time")]
    public required DateTime Timestamp { get; init; }

    /// <summary>
    /// [<c>remaining</c>] Gets the remaining quantity, also zero for rejections.
    /// </summary>
    [JsonPropertyName("remaining")]
    public decimal? Remaining { get; init; }

    /// <summary>
    /// [<c>trade_id</c>] Identifies this match on a fill event.
    /// </summary>
    [JsonPropertyName("trade_id")]
    public string? TradeId { get; init; }

    /// <summary>
    /// [<c>matched_as</c>] Gets the liquidity role for this execution.
    /// </summary>
    [JsonPropertyName("matched_as")]
    public string? Role { get; init; }

    /// <summary>
    /// [<c>matched_amount</c>] Gets this execution's base quantity.
    /// </summary>
    [JsonPropertyName("matched_amount")]
    public decimal? MatchedQuantity { get; init; }

    /// <summary>
    /// [<c>matched_price_avg</c>] Gets this execution's matching price.
    /// </summary>
    [JsonPropertyName("matched_price_avg")]
    public decimal? MatchedPrice { get; init; }

    /// <summary>
    /// [<c>price_avg</c>] Gets the final average execution price.
    /// </summary>
    [JsonPropertyName("price_avg")]
    public decimal? AveragePrice { get; init; }

    /// <summary>
    /// [<c>cum_quote_amount</c>] Gets the cumulative quote amount.
    /// </summary>
    [JsonPropertyName("cum_quote_amount")]
    public decimal? QuoteFilled { get; init; }

    /// <summary>
    /// [<c>fee</c>] Gets the fee charged for this match.
    /// </summary>
    [JsonPropertyName("fee")]
    public decimal? Fee { get; init; }

    /// <summary>
    /// [<c>fee_currency</c>] Gets the charged currency.
    /// </summary>
    [JsonPropertyName("fee_currency")]
    public string? FeeAsset { get; init; }

    /// <summary>
    /// [<c>bals</c>] Gets available balances for affected currencies.
    /// </summary>
    [JsonPropertyName("bals")]
    public OneTradingTradingBalance[]? Available { get; init; }

    /// <summary>
    /// [<c>lckd_bals</c>] Gets the corresponding spot holds.
    /// </summary>
    [JsonPropertyName("lckd_bals")]
    public OneTradingTradingBalance[]? Locked { get; init; }

    /// <summary>
    /// [<c>uid</c>] Identifies the futures user when supplied.
    /// </summary>
    [JsonPropertyName("uid")]
    public long? UserId { get; init; }

    /// <summary>
    /// [<c>margin_used</c>] Gets committed futures margin.
    /// </summary>
    [JsonPropertyName("margin_used")]
    public decimal? MarginUsed { get; init; }

    /// <summary>
    /// [<c>open_volume</c>] Gets signed position volume following a futures execution.
    /// </summary>
    [JsonPropertyName("open_volume")]
    public decimal? OpenVolume { get; init; }

    /// <summary>
    /// [<c>open_position</c>] Gets the corresponding position value.
    /// </summary>
    [JsonPropertyName("open_position")]
    public decimal? OpenPosition { get; init; }

    /// <summary>
    /// [<c>position_id</c>] Identifies the futures position touched by the execution.
    /// </summary>
    [JsonPropertyName("position_id")]
    public string? PositionId { get; init; }

    /// <summary>
    /// [<c>position_update_sequence</c>] Gets the revision within this position.
    /// </summary>
    [JsonPropertyName("position_update_sequence")]
    public long? PositionSequence { get; init; }

    /// <summary>
    /// [<c>total_profit</c>] Gets cumulative position profit.
    /// </summary>
    [JsonPropertyName("total_profit")]
    public decimal? TotalProfit { get; init; }

    /// <summary>
    /// [<c>liquidation</c>] Identifies a liquidation order when present.
    /// </summary>
    [JsonPropertyName("liquidation")]
    public bool? Liquidation { get; init; }
}
