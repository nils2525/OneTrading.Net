using CryptoExchange.Net.Converters.SystemTextJson;
using System.Text.Json.Serialization;

namespace OneTrading.Net.Objects.Models;

/// <summary>
/// Reports a market snapshot and rolling 24-hour trading statistics.
/// </summary>
[SerializationModel]
public sealed record OneTradingTicker
{
    /// <summary>
    /// [<c>instrument_code</c>] Gets the native instrument code.
    /// </summary>
    [JsonPropertyName("instrument_code")]
    public required string Symbol { get; init; }

    /// <summary>
    /// [<c>state</c>] Gets the current trading state.
    /// </summary>
    [JsonPropertyName("state")]
    public required string State { get; init; }

    /// <summary>
    /// [<c>type</c>] Gets the market type.
    /// </summary>
    [JsonPropertyName("type")]
    public required string Type { get; init; }

    /// <summary>
    /// [<c>last_price</c>] Gets the last trade price, or zero if there were no trades in the last day.
    /// </summary>
    [JsonPropertyName("last_price")]
    public required decimal LastPrice { get; init; }

    /// <summary>
    /// [<c>highest_bid</c>] Gets the best bid, or zero when absent.
    /// </summary>
    [JsonPropertyName("highest_bid")]
    public required decimal BestBidPrice { get; init; }

    /// <summary>
    /// [<c>lowest_ask</c>] Gets the best ask, or zero when absent.
    /// </summary>
    [JsonPropertyName("lowest_ask")]
    public required decimal BestAskPrice { get; init; }

    /// <summary>
    /// [<c>sequence</c>] Gets the rounded book snapshot time in Unix nanoseconds, or zero when absent.
    /// </summary>
    [JsonPropertyName("sequence")]
    public required long Sequence { get; init; }

    /// <summary>
    /// [<c>high</c>] Gets the highest traded price in the last day.
    /// </summary>
    [JsonPropertyName("high")]
    public required decimal HighPrice { get; init; }

    /// <summary>
    /// [<c>low</c>] Gets the lowest traded price in the last day.
    /// </summary>
    [JsonPropertyName("low")]
    public required decimal LowPrice { get; init; }

    /// <summary>
    /// [<c>price_change</c>] Gets the absolute change from the first trade in the last day.
    /// </summary>
    [JsonPropertyName("price_change")]
    public required decimal PriceChange { get; init; }

    /// <summary>
    /// [<c>price_change_percentage</c>] Gets the percentage change from the first trade in the last day.
    /// </summary>
    [JsonPropertyName("price_change_percentage")]
    public required decimal PriceChangePercentage { get; init; }

    /// <summary>
    /// [<c>base_volume</c>] Gets the volume traded on One Trading in base units.
    /// </summary>
    [JsonPropertyName("base_volume")]
    public required decimal BaseVolume { get; init; }

    /// <summary>
    /// [<c>quote_volume</c>] Gets the volume traded on One Trading in quote units.
    /// </summary>
    [JsonPropertyName("quote_volume")]
    public required decimal QuoteVolume { get; init; }

    /// <summary>
    /// [<c>global_volume</c>] Gets the market-wide volume reported by CoinGecko.
    /// </summary>
    [JsonPropertyName("global_volume")]
    public required decimal GlobalVolume { get; init; }

    /// <summary>
    /// [<c>open_interest</c>] Gets futures open interest in the base asset.
    /// </summary>
    [JsonPropertyName("open_interest")]
    public decimal? OpenInterest { get; init; }

    /// <summary>
    /// [<c>open_interest_usd</c>] Gets futures open interest in USD, if available.
    /// </summary>
    [JsonPropertyName("open_interest_usd")]
    public decimal? OpenInterestUsd { get; init; }

    /// <summary>
    /// [<c>mark_price</c>] Gets the current futures mark price, if available.
    /// </summary>
    [JsonPropertyName("mark_price")]
    public decimal? MarkPrice { get; init; }

    /// <summary>
    /// [<c>funding_rate</c>] Gets the current futures funding rate, if available.
    /// </summary>
    [JsonPropertyName("funding_rate")]
    public decimal? FundingRate { get; init; }

    /// <summary>
    /// [<c>next_funding_payment</c>] Gets the next funding payment time in UTC, if known.
    /// </summary>
    [JsonPropertyName("next_funding_payment")]
    public DateTime? NextFundingPayment { get; init; }
}
