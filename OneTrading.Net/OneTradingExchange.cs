using CryptoExchange.Net.SharedApis;

namespace OneTrading.Net;

/// <summary>
/// Provides the exchange identity and market identifiers for <see href="https://docs.onetrading.com/"/>.
/// </summary>
public static class OneTradingExchange
{
    /// <summary>
    /// Gets the name used by both native clients.
    /// </summary>
    public const string ExchangeName = "OneTrading";

    /// <summary>
    /// Gets the request gates shared by clients connecting to One Trading.
    /// </summary>
    public static OneTradingRateLimiters RateLimiter { get; } = new();

    /// <summary>
    /// Formats a spot or linear futures instrument code. One Trading uses the same suffix for
    /// its funding-bearing dated contracts and legacy perpetuals, independent of expiry.
    /// </summary>
    public static string FormatSymbol(string baseAsset, string quoteAsset, TradingMode tradingMode, DateTime? deliverDate = null)
        => tradingMode switch
        {
            TradingMode.Spot => $"{baseAsset}_{quoteAsset}".ToUpperInvariant(),
            TradingMode.DeliveryLinear or TradingMode.PerpetualLinear => $"{baseAsset}_{quoteAsset}_P".ToUpperInvariant(),
            _ => throw new NotSupportedException($"One Trading has no {tradingMode} market.")
        };
}
