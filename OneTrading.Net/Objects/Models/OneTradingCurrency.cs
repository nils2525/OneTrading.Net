using CryptoExchange.Net.Converters.SystemTextJson;
using System.Text.Json.Serialization;

namespace OneTrading.Net.Objects.Models;

/// <summary>
/// Describes a currency and its deposit networks.
/// </summary>
[SerializationModel]
public sealed record OneTradingCurrency
{
    /// <summary>
    /// [<c>code</c>] Gets the currency code.
    /// </summary>
    [JsonPropertyName("code")]
    public required string Code { get; init; }

    /// <summary>
    /// [<c>precision</c>] Gets the number of decimal places used for the currency.
    /// </summary>
    [JsonPropertyName("precision")]
    public required int Precision { get; init; }

    /// <summary>
    /// [<c>unified_cryptoasset_id</c>] Gets the CoinMarketCap identifier, or zero for fiat currencies.
    /// </summary>
    [JsonPropertyName("unified_cryptoasset_id")]
    public required int UnifiedCryptoAssetId { get; init; }

    /// <summary>
    /// [<c>name</c>] Gets the currency name.
    /// </summary>
    [JsonPropertyName("name")]
    public required string Name { get; init; }

    /// <summary>
    /// [<c>collateral_percentage</c>] Gets the percentage usable as collateral when supplied.
    /// </summary>
    [JsonPropertyName("collateral_percentage")]
    public int? CollateralPercentage { get; init; }

    /// <summary>
    /// [<c>networks</c>] Gets the networks that accept deposits of this currency.
    /// </summary>
    [JsonPropertyName("networks")]
    public required OneTradingNetwork[] Networks { get; init; }
}
