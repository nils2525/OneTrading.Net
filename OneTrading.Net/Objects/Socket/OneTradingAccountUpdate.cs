using CryptoExchange.Net.Converters.SystemTextJson;
using System.Text.Json.Serialization;

namespace OneTrading.Net.Objects.Socket;

/// <summary>
/// Reports non-order activity on TRADING, including settlements and funding that may change balances.
/// </summary>
[SerializationModel]
public sealed record OneTradingAccountUpdate
{
    /// <summary>
    /// [<c>type</c>] Identifies the kind of non-order update.
    /// </summary>
    [JsonPropertyName("type")]
    public required string Type { get; init; }

    /// <summary>
    /// [<c>channel_name</c>] Identifies the trading channel.
    /// </summary>
    [JsonPropertyName("channel_name")]
    public required string Channel { get; init; }

    /// <summary>
    /// [<c>event</c>] Gets the event category.
    /// </summary>
    [JsonPropertyName("event")]
    public string? Event { get; init; }

    /// <summary>
    /// [<c>status</c>] Gets the margin or adjustment status.
    /// </summary>
    [JsonPropertyName("status")]
    public string? Status { get; init; }

    /// <summary>
    /// [<c>time</c>] Gets the event time when supplied.
    /// </summary>
    [JsonPropertyName("time")]
    public DateTime? Timestamp { get; init; }

    /// <summary>
    /// [<c>instrument_code</c>] Gets the affected instrument or currency.
    /// </summary>
    [JsonPropertyName("instrument_code")]
    public string? Symbol { get; init; }

    /// <summary>
    /// [<c>amount</c>] Gets the balance adjustment.
    /// </summary>
    [JsonPropertyName("amount")]
    public decimal? Amount { get; init; }

    /// <summary>
    /// [<c>new_balance</c>] Gets the balance after the adjustment.
    /// </summary>
    [JsonPropertyName("new_balance")]
    public decimal? NewBalance { get; init; }

    /// <summary>
    /// [<c>assigned_margin</c>] Gets the assigned margin.
    /// </summary>
    [JsonPropertyName("assigned_margin")]
    public decimal? AssignedMargin { get; init; }

    /// <summary>
    /// [<c>cash_balance</c>] Gets the cash balance.
    /// </summary>
    [JsonPropertyName("cash_balance")]
    public decimal? CashBalance { get; init; }

    /// <summary>
    /// [<c>maintenance_margin</c>] Gets the required maintenance margin.
    /// </summary>
    [JsonPropertyName("maintenance_margin")]
    public decimal? MaintenanceMargin { get; init; }

    /// <summary>
    /// [<c>maintenance_used</c>] Gets the maintenance collateral in use.
    /// </summary>
    [JsonPropertyName("maintenance_used")]
    public decimal? MaintenanceUsed { get; init; }

    /// <summary>
    /// [<c>margin_used</c>] Gets committed margin.
    /// </summary>
    [JsonPropertyName("margin_used")]
    public decimal? MarginUsed { get; init; }

    /// <summary>
    /// [<c>estimated_profit</c>] Gets the estimated profit.
    /// </summary>
    [JsonPropertyName("estimated_profit")]
    public decimal? EstimatedProfit { get; init; }

    /// <summary>
    /// [<c>ratio</c>] Gets the maintenance ratio.
    /// </summary>
    [JsonPropertyName("ratio")]
    public decimal? Ratio { get; init; }

    /// <summary>
    /// [<c>direction</c>] Gets the position direction.
    /// </summary>
    [JsonPropertyName("direction")]
    public string? Direction { get; init; }

    /// <summary>
    /// [<c>open_position</c>] Gets the position value.
    /// </summary>
    [JsonPropertyName("open_position")]
    public decimal? OpenPosition { get; init; }

    /// <summary>
    /// [<c>open_volume</c>] Gets the position volume.
    /// </summary>
    [JsonPropertyName("open_volume")]
    public decimal? OpenVolume { get; init; }

    /// <summary>
    /// [<c>pending_buy_size</c>] Gets the outstanding buy size.
    /// </summary>
    [JsonPropertyName("pending_buy_size")]
    public decimal? PendingBuy { get; init; }

    /// <summary>
    /// [<c>pending_sell_size</c>] Gets the outstanding sell size.
    /// </summary>
    [JsonPropertyName("pending_sell_size")]
    public decimal? PendingSell { get; init; }

    /// <summary>
    /// [<c>profit</c>] Gets settlement profit.
    /// </summary>
    [JsonPropertyName("profit")]
    public decimal? Profit { get; init; }

    /// <summary>
    /// [<c>total_profit</c>] Gets cumulative profit.
    /// </summary>
    [JsonPropertyName("total_profit")]
    public decimal? TotalProfit { get; init; }

    /// <summary>
    /// [<c>account_ratio</c>] Gets the account margin ratio.
    /// </summary>
    [JsonPropertyName("account_ratio")]
    public decimal? AccountRatio { get; init; }

    /// <summary>
    /// [<c>quote_currency_balance</c>] Gets the balance in quote units.
    /// </summary>
    [JsonPropertyName("quote_currency_balance")]
    public decimal? QuoteBalance { get; init; }

    /// <summary>
    /// [<c>mark_price</c>] Gets the mark used for settlement.
    /// </summary>
    [JsonPropertyName("mark_price")]
    public decimal? MarkPrice { get; init; }

    /// <summary>
    /// [<c>funding_rate</c>] Gets the funding rate in percentage points.
    /// </summary>
    [JsonPropertyName("funding_rate")]
    public decimal? FundingRate { get; init; }

    /// <summary>
    /// [<c>funding_payment</c>] Gets the signed funding payment.
    /// </summary>
    [JsonPropertyName("funding_payment")]
    public decimal? FundingPayment { get; init; }
}
