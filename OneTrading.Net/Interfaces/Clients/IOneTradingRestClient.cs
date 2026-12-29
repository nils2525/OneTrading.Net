using CryptoExchange.Net.Authentication;
using CryptoExchange.Net.Interfaces.Clients;

namespace OneTrading.Net.Interfaces.Clients;

/// <summary>
/// Provides the public <see href="https://docs.onetrading.com/docs/exchange/rest">One Trading REST API</see>.
/// </summary>
public interface IOneTradingRestClient : IRestClient<HMACCredential>
{
    /// <summary>
    /// Gets the exchange's market data endpoints.
    /// </summary>
    IOneTradingRestClientExchangeApi ExchangeApi { get; }
}
