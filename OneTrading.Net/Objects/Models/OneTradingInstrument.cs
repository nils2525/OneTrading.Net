using CryptoExchange.Net.Converters.SystemTextJson;
using System.Text.Json.Serialization;

namespace OneTrading.Net.Objects.Models;

/// <summary>
/// Describes a spot or futures instrument, including closed markets.
/// </summary>
[SerializationModel]
public sealed record OneTradingInstrument
{
    /// <summary>
    /// [<c>id</c>] Gets the native instrument code.
    /// </summary>
    [JsonPropertyName("id")]
    public required string Symbol { get; init; }

    /// <summary>
    /// [<c>type</c>] Gets the native instrument type.
    /// </summary>
    [JsonPropertyName("type")]
    public required string Type { get; init; }

    /// <summary>
    /// [<c>state</c>] Gets the current trading state.
    /// </summary>
    [JsonPropertyName("state")]
    public required string State { get; init; }

    /// <summary>
    /// [<c>base</c>] Gets the base asset.
    /// </summary>
    [JsonPropertyName("base")]
    public required OneTradingInstrumentAsset BaseAsset { get; init; }

    /// <summary>
    /// [<c>quote</c>] Gets the quote asset.
    /// </summary>
    [JsonPropertyName("quote")]
    public required OneTradingInstrumentAsset QuoteAsset { get; init; }

    /// <summary>
    /// [<c>amount_precision</c>] Gets the number of decimal places allowed for base quantities.
    /// </summary>
    [JsonPropertyName("amount_precision")]
    public required int AmountPrecision { get; init; }

    /// <summary>
    /// [<c>market_precision</c>] Gets the number of decimal places allowed for prices.
    /// </summary>
    [JsonPropertyName("market_precision")]
    public required int MarketPrecision { get; init; }

    /// <summary>
    /// [<c>min_size</c>] Gets the minimum order value in the quote asset.
    /// </summary>
    [JsonPropertyName("min_size")]
    public required decimal MinSize { get; init; }

    /// <summary>
    /// [<c>min_price</c>] Gets the minimum order price.
    /// </summary>
    [JsonPropertyName("min_price")]
    public required decimal MinPrice { get; init; }

    /// <summary>
    /// [<c>max_price</c>] Gets the maximum order price.
    /// </summary>
    [JsonPropertyName("max_price")]
    public required decimal MaxPrice { get; init; }

    /// <summary>
    /// [<c>contract_duration</c>] Gets the term of a dated contract.
    /// </summary>
    [JsonPropertyName("contract_duration")]
    public string? ContractDuration { get; init; }

    /// <summary>
    /// [<c>contract_expiry_date</c>] Gets the expiry date of a dated contract.
    /// </summary>
    [JsonPropertyName("contract_expiry_date")]
    public DateOnly? ContractExpiryDate { get; init; }

    /// <summary>
    /// [<c>funding_period</c>] Gets the legacy funding interval in minutes, if applicable.
    /// </summary>
    [JsonPropertyName("funding_period")]
    public int? FundingPeriod { get; init; }

    /// <summary>
    /// [<c>funding_schedule</c>] Gets the funding schedule for a futures contract.
    /// </summary>
    [JsonPropertyName("funding_schedule")]
    public OneTradingFundingSchedule? FundingSchedule { get; init; }

    /// <summary>
    /// [<c>price_collar_percentage</c>] Gets the order price band around the mark price, in percent.
    /// </summary>
    [JsonPropertyName("price_collar_percentage")]
    public decimal? PriceCollarPercentage { get; init; }

    /// <summary>
    /// [<c>max_leverage</c>] Gets the market leverage limit when published.
    /// </summary>
    [JsonPropertyName("max_leverage")]
    public int? MaxLeverage { get; init; }

    /// <summary>
    /// [<c>market_offset</c>] Gets the offset applied to funding times in seconds.
    /// </summary>
    [JsonPropertyName("market_offset")]
    public int? MarketOffset { get; init; }

    /// <summary>
    /// [<c>max_order_value</c>] Gets the maximum order value in the quote asset, if capped.
    /// </summary>
    [JsonPropertyName("max_order_value")]
    public decimal? MaxOrderValue { get; init; }

    /// <summary>
    /// [<c>max_position_size</c>] Gets the position limits by customer segment when available.
    /// </summary>
    [JsonPropertyName("max_position_size")]
    public OneTradingPositionLimits? MaxPositionSize { get; init; }
}
