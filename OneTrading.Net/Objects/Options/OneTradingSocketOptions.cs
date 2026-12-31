using CryptoExchange.Net.Authentication;
using CryptoExchange.Net.Objects.Options;

namespace OneTrading.Net.Objects.Options;

/// <summary>
/// Configures the One Trading market data and trading socket.
/// </summary>
public sealed class OneTradingSocketOptions : SocketExchangeOptions<OneTradingEnvironment, HMACCredential>
{
    /// <summary>
    /// Gets the settings specific to the exchange API.
    /// </summary>
    public SocketApiOptions ExchangeOptions { get; } = new();

    /// <summary>
    /// Creates a configuration for live streaming with one independently removable batch per socket.
    /// </summary>
    public OneTradingSocketOptions()
    {
        Environment = OneTradingEnvironment.Live;
        SocketSubscriptionsCombineTarget = 1;
        // The server sends a heartbeat every ten seconds, even when markets are quiet.
        SocketNoDataTimeout = TimeSpan.FromSeconds(30);
    }

    /// <summary>
    /// Copies the socket settings into the supplied options, including the per-API overrides.
    /// </summary>
    internal OneTradingSocketOptions Set(OneTradingSocketOptions target)
    {
        base.Set(target);
        target.SocketIndividualSubscriptionCombineTarget = SocketIndividualSubscriptionCombineTarget;
        target.ConnectDelayAfterRateLimited = ConnectDelayAfterRateLimited;
        ExchangeOptions.Set(target.ExchangeOptions);
        return target;
    }

    /// <summary>
    /// Creates independent options for a routed socket client.
    /// </summary>
    public OneTradingSocketOptions Copy() => Set(new OneTradingSocketOptions());
}
