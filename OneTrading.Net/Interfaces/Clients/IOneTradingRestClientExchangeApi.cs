using CryptoExchange.Net.Authentication;
using CryptoExchange.Net.Interfaces.Clients;
using CryptoExchange.Net.Objects;
using OneTrading.Net.Objects.Models;

namespace OneTrading.Net.Interfaces.Clients;

/// <summary>
/// Queries One Trading's public spot and futures market data.
/// </summary>
public interface IOneTradingRestClientExchangeApi : IRestApiClient<HMACCredential>
{
    /// <summary>
    /// Gets the <see href="https://docs.onetrading.com/docs/exchange/rest/public/time">server time</see> in UTC.
    /// </summary>
    Task<HttpResult<DateTime>> GetServerTimeAsync(CancellationToken ct = default);

    /// <summary>
    /// Gets all <see href="https://docs.onetrading.com/docs/exchange/rest/public/currencies">currencies and deposit networks</see>
    /// or, when <paramref name="fiatOnly"/> is set, only fiat currencies.
    /// </summary>
    Task<HttpResult<OneTradingCurrency[]>> GetCurrenciesAsync(bool fiatOnly = false, CancellationToken ct = default);

    /// <summary>
    /// Gets all <see href="https://docs.onetrading.com/docs/exchange/rest/public/instruments">instruments</see>, including closed ones.
    /// </summary>
    Task<HttpResult<OneTradingInstrument[]>> GetInstrumentsAsync(CancellationToken ct = default);

    /// <summary>
    /// Gets the <see href="https://docs.onetrading.com/docs/exchange/rest/public/order-book">top order book level</see>
    /// on each side of the specified market.
    /// </summary>
    Task<HttpResult<OneTradingOrderBook>> GetOrderBookAsync(string symbol, CancellationToken ct = default);

    /// <summary>
    /// Gets the <see href="https://docs.onetrading.com/docs/exchange/rest/public/market-ticker">24-hour ticker snapshots</see> for all markets.
    /// </summary>
    Task<HttpResult<OneTradingTicker[]>> GetTickersAsync(CancellationToken ct = default);

    /// <summary>
    /// Gets the <see href="https://docs.onetrading.com/docs/exchange/rest/public/market-ticker-for-instrument">24-hour ticker snapshot</see>
    /// for the specified market.
    /// </summary>
    Task<HttpResult<OneTradingTicker>> GetTickerAsync(string symbol, CancellationToken ct = default);
}
