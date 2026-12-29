using CryptoExchange.Net.RateLimiting;
using CryptoExchange.Net.RateLimiting.Interfaces;

namespace OneTrading.Net;

/// <summary>
/// Separates REST and WebSocket backoff. The published per-account order limits do not
/// apply to these public data calls, so the gates honor server-directed backoff only.
/// </summary>
public sealed class OneTradingRateLimiters
{
    /// <summary>
    /// Gets the gate for public HTTP requests.
    /// </summary>
    internal IRateLimitGate Rest { get; } = new RateLimitGate("REST");

    /// <summary>
    /// Gets the gate for socket connections and subscription requests.
    /// </summary>
    internal IRateLimitGate Socket { get; } = new RateLimitGate("WebSocket");

    /// <summary>
    /// Reports throttling on either transport.
    /// </summary>
    public event Action<RateLimitEvent>? RateLimitTriggered;

    /// <summary>
    /// Forwards throttling notifications from both public transports.
    /// </summary>
    internal OneTradingRateLimiters()
    {
        Rest.RateLimitTriggered += limit => RateLimitTriggered?.Invoke(limit);
        Socket.RateLimitTriggered += limit => RateLimitTriggered?.Invoke(limit);
    }
}
