using CryptoExchange.Net.Converters.SystemTextJson;
using System.Text.Json.Serialization;

namespace OneTrading.Net.Objects.Models;

/// <summary>
/// Describes one net futures position and its latest settlement.
/// </summary>
[SerializationModel]
public sealed record OneTradingPosition
{
    /// <summary>
    /// [<c>instrument_code</c>] Gets the contract code.
    /// </summary>
    [JsonPropertyName("instrument_code")]
    public required string Symbol { get; init; }

    /// <summary>
    /// [<c>direction</c>] Gets the long or short side.
    /// </summary>
    [JsonPropertyName("direction")]
    public required string Direction { get; init; }

    /// <summary>
    /// [<c>open_volume</c>] Gets the open contract volume.
    /// </summary>
    [JsonPropertyName("open_volume")]
    public required decimal OpenVolume { get; init; }

    /// <summary>
    /// [<c>open_position</c>] Gets the open notional.
    /// </summary>
    [JsonPropertyName("open_position")]
    public required decimal OpenPosition { get; init; }

    /// <summary>
    /// [<c>last_settlement</c>] Gets the most recent settlement amount.
    /// </summary>
    [JsonPropertyName("last_settlement")]
    public decimal? LastSettlement { get; init; }

    /// <summary>
    /// [<c>mark_price</c>] Gets the settlement mark price.
    /// </summary>
    [JsonPropertyName("mark_price")]
    public decimal? MarkPrice { get; init; }

    /// <summary>
    /// [<c>realised_pnl</c>] Gets realized profit and loss.
    /// </summary>
    [JsonPropertyName("realised_pnl")]
    public decimal? RealizedPnl { get; init; }

    /// <summary>
    /// [<c>settlement_currency</c>] Gets the settlement currency.
    /// </summary>
    [JsonPropertyName("settlement_currency")]
    public string? SettlementCurrency { get; init; }

    /// <summary>
    /// [<c>last_settlement_timestamp</c>] Gets the most recent settlement time.
    /// </summary>
    [JsonPropertyName("last_settlement_timestamp")]
    public DateTime? LastSettlementTime { get; init; }

    /// <summary>
    /// [<c>type</c>] Gets the contract type.
    /// </summary>
    [JsonPropertyName("type")]
    public string? Type { get; init; }

    /// <summary>
    /// [<c>contract_expiry_date</c>] Gets the expiry date of a dated contract.
    /// </summary>
    [JsonPropertyName("contract_expiry_date")]
    public DateOnly? ContractExpiryDate { get; init; }

    /// <summary>
    /// [<c>contract_duration</c>] Gets the contract duration.
    /// </summary>
    [JsonPropertyName("contract_duration")]
    public string? ContractDuration { get; init; }
}
