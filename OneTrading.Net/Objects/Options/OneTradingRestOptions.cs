using CryptoExchange.Net.Authentication;
using CryptoExchange.Net.Objects.Options;

namespace OneTrading.Net.Objects.Options;

/// <summary>
/// Configures the One Trading REST client and its public exchange API.
/// </summary>
public sealed class OneTradingRestOptions : RestExchangeOptions<OneTradingEnvironment, HMACCredential>
{
    /// <summary>
    /// Gets the options for the exchange API.
    /// </summary>
    public RestApiOptions ExchangeOptions { get; } = new();

    /// <summary>
    /// Creates a client configuration for the live exchange.
    /// </summary>
    public OneTradingRestOptions()
    {
        Environment = OneTradingEnvironment.Live;
    }

    /// <summary>
    /// Copies these options to an independent client configuration.
    /// </summary>
    internal OneTradingRestOptions Set(OneTradingRestOptions target)
    {
        base.Set(target);
        ExchangeOptions.Set(target.ExchangeOptions);
        return target;
    }
}
