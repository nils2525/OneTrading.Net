using CryptoExchange.Net.Converters.SystemTextJson;
using System.Text.Json.Serialization;

namespace OneTrading.Net.Objects.Models;

/// <summary>
/// Describes one signed funding settlement on a futures position.
/// </summary>
[SerializationModel]
public sealed record OneTradingFundingPayment
{
    /// <summary>
    /// [<c>account_id</c>] Gets the account identifier.
    /// </summary>
    [JsonPropertyName("account_id")]
    public required string AccountId { get; init; }

    /// <summary>
    /// [<c>position_id</c>] Gets the native position identifier.
    /// </summary>
    [JsonPropertyName("position_id")]
    public required string PositionId { get; init; }

    /// <summary>
    /// [<c>instrument_code</c>] Gets the futures instrument code.
    /// </summary>
    [JsonPropertyName("instrument_code")]
    public required string Symbol { get; init; }

    /// <summary>
    /// [<c>funding_rate</c>] Gets the applied funding rate.
    /// </summary>
    [JsonPropertyName("funding_rate")]
    public required decimal Rate { get; init; }

    /// <summary>
    /// [<c>mark_price</c>] Gets the mark at settlement.
    /// </summary>
    [JsonPropertyName("mark_price")]
    public required decimal MarkPrice { get; init; }

    /// <summary>
    /// [<c>funding_payment</c>] Gets the signed settlement amount.
    /// </summary>
    [JsonPropertyName("funding_payment")]
    public required decimal Payment { get; init; }

    /// <summary>
    /// [<c>cash_balance</c>] Gets the cash balance after settlement.
    /// </summary>
    [JsonPropertyName("cash_balance")]
    public required decimal CashBalance { get; init; }

    /// <summary>
    /// [<c>time</c>] Gets the UTC settlement time.
    /// </summary>
    [JsonPropertyName("time")]
    public required DateTime Timestamp { get; init; }

    /// <summary>
    /// [<c>time_nanos</c>] Gets the precise settlement timestamp.
    /// </summary>
    [JsonPropertyName("time_nanos")]
    public string? TimeNanos { get; init; }
}
