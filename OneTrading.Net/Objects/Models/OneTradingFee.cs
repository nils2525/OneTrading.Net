using CryptoExchange.Net.Converters.SystemTextJson;
using System.Text.Json.Serialization;

namespace OneTrading.Net.Objects.Models;

/// <summary>
/// Reports the actual charged currency and amount for one fill.
/// </summary>
[SerializationModel]
public sealed record OneTradingFee
{
    /// <summary>
    /// [<c>fee_amount</c>] Gets the amount charged.
    /// </summary>
    [JsonPropertyName("fee_amount")]
    public required decimal Amount { get; init; }

    /// <summary>
    /// [<c>fee_amount_position</c>] Gets the fee allocated to the requested position.
    /// </summary>
    [JsonPropertyName("fee_amount_position")]
    public decimal? PositionAmount { get; init; }

    /// <summary>
    /// [<c>fee_currency</c>] Identifies the charged currency.
    /// </summary>
    [JsonPropertyName("fee_currency")]
    public required string Asset { get; init; }
}
