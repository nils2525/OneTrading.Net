using CryptoExchange.Net.Objects;
using CryptoExchange.Net.RateLimiting;
using CryptoExchange.Net.RateLimiting.Filters;
using CryptoExchange.Net.RateLimiting.Guards;
using CryptoExchange.Net.RateLimiting.Interfaces;

namespace OneTrading.Net;

/// <summary>
/// Separates public market data, private operations and WebSocket backoff.
/// </summary>
public sealed class OneTradingRateLimiters
{
    /// <summary>
    /// Gets the gate for public HTTP requests.
    /// </summary>
    internal IRateLimitGate Rest { get; } = new RateLimitGate("REST");

    /// <summary>
    /// Uses the retail limit of 600 requests per minute per key. Multiple keys belonging to
    /// the same holder also share a server-side budget.
    /// </summary>
    internal IRateLimitGate Account { get; } = new RateLimitGate("Account")
        .AddGuard(new RateLimitGuard(RateLimitGuard.PerApiKey, new AuthenticatedEndpointFilter(true),
            600, TimeSpan.FromMinutes(1), RateLimitWindowType.Sliding));

    /// <summary>
    /// Gets the gate for socket connections and subscription requests.
    /// </summary>
    internal IRateLimitGate Socket { get; } = new RateLimitGate("WebSocket");

    /// <summary>
    /// Reports throttling on all transports.
    /// </summary>
    public event Action<RateLimitEvent>? RateLimitTriggered;

    /// <summary>
    /// Forwards throttling notifications from all transports.
    /// </summary>
    internal OneTradingRateLimiters()
    {
        Rest.RateLimitTriggered += limit => RateLimitTriggered?.Invoke(limit);
        Account.RateLimitTriggered += limit => RateLimitTriggered?.Invoke(limit);
        Socket.RateLimitTriggered += limit => RateLimitTriggered?.Invoke(limit);
    }
}
