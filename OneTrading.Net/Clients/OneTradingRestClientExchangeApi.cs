using CryptoExchange.Net.Authentication;
using CryptoExchange.Net.Clients;
using CryptoExchange.Net.Converters.SystemTextJson;
using CryptoExchange.Net.Interfaces;
using CryptoExchange.Net.Objects;
using CryptoExchange.Net.Objects.Errors;
using CryptoExchange.Net.SharedApis;
using Microsoft.Extensions.Logging;
using OneTrading.Net.Clients.MessageHandlers;
using OneTrading.Net.Interfaces.Clients;
using OneTrading.Net.Objects.Models;
using OneTrading.Net.Objects.Options;

namespace OneTrading.Net.Clients;

/// <inheritdoc />
internal sealed class OneTradingRestClientExchangeApi : RestApiClient<OneTradingEnvironment, OneTradingAuthenticationProvider, HMACCredential>,
    IOneTradingRestClientExchangeApi
{
    #region Statics
    private static readonly RequestDefinitionCache Definitions = new();
    private const string MarketTickerPath = "/v1/market-ticker";
    #endregion

    #region Properties
    /// <inheritdoc />
    protected override ErrorMapping ErrorMapping => OneTradingErrors.RestErrors;

    /// <inheritdoc />
    protected override OneTradingRestMessageHandler MessageHandler { get; } = new();
    #endregion

    #region Constructors
    /// <summary>
    /// Creates the exchange API client for the selected environment.
    /// </summary>
    internal OneTradingRestClientExchangeApi(ILoggerFactory? loggerFactory, HttpClient? httpClient, OneTradingRestOptions options)
        : base(loggerFactory, OneTradingExchange.ExchangeName, httpClient, options.Environment.RestBaseAddress, options, options.ExchangeOptions)
    { }
    #endregion

    #region Methods
    private Task<HttpResult<T>> GetAsync<T>(string path, CancellationToken ct, Parameters? parameters = null, bool dynamicPath = false)
    {
        var request = Definitions.GetOrCreate(HttpMethod.Get, BaseAddress, path, OneTradingExchange.RateLimiter.Rest,
            preventCaching: true, cacheDefinition: !dynamicPath);
        return SendAsync<T>(request, parameters, ct);
    }

    /// <inheritdoc />
    protected override IMessageSerializer CreateSerializer()
        => new SystemTextJsonMessageSerializer(MessageHandler.Options);

    /// <inheritdoc />
    protected override OneTradingAuthenticationProvider CreateAuthenticationProvider(HMACCredential credentials)
        => new(credentials);

    /// <inheritdoc />
    protected override Task<HttpResult<DateTime>> GetServerTimestampAsync()
        => GetServerTimeAsync();

    /// <inheritdoc />
    public override string FormatSymbol(string baseAsset, string quoteAsset, TradingMode tradingMode, DateTime? deliverDate = null)
        => OneTradingExchange.FormatSymbol(baseAsset, quoteAsset, tradingMode, deliverDate);

    /// <inheritdoc />
    public async Task<HttpResult<DateTime>> GetServerTimeAsync(CancellationToken ct = default)
    {
        var result = await GetAsync<OneTradingServerTime>("/v1/time", ct).ConfigureAwait(false);
        return result.Success ? HttpResult.Ok(result, result.Data.Time) : HttpResult.Fail<DateTime>(result);
    }

    /// <inheritdoc />
    public Task<HttpResult<OneTradingCurrency[]>> GetCurrenciesAsync(bool fiatOnly = false, CancellationToken ct = default)
    {
        var parameters = fiatOnly ? new Parameters(ParameterSerializationSettings.Default) { { "type", "fiat" } } : null;
        return GetAsync<OneTradingCurrency[]>("/v1/currencies", ct, parameters);
    }

    /// <inheritdoc />
    public Task<HttpResult<OneTradingInstrument[]>> GetInstrumentsAsync(CancellationToken ct = default)
        => GetAsync<OneTradingInstrument[]>("/v1/instruments", ct);

    /// <inheritdoc />
    public Task<HttpResult<OneTradingOrderBook>> GetOrderBookAsync(string symbol, CancellationToken ct = default)
    {
        var parameters = new Parameters(ParameterSerializationSettings.Default) { { "depth", 1 } };
        return GetAsync<OneTradingOrderBook>($"/v1/order-book/{Uri.EscapeDataString(symbol)}", ct, parameters, dynamicPath: true);
    }

    /// <inheritdoc />
    public Task<HttpResult<OneTradingTicker[]>> GetTickersAsync(CancellationToken ct = default)
        => GetAsync<OneTradingTicker[]>(MarketTickerPath, ct);

    /// <inheritdoc />
    public Task<HttpResult<OneTradingTicker>> GetTickerAsync(string symbol, CancellationToken ct = default)
        => GetAsync<OneTradingTicker>($"{MarketTickerPath}/{Uri.EscapeDataString(symbol)}", ct, dynamicPath: true);
    #endregion
}
