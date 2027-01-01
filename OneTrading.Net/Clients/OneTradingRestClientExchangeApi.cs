using CryptoExchange.Net.Authentication;
using CryptoExchange.Net.Clients;
using CryptoExchange.Net.Converters.SystemTextJson;
using CryptoExchange.Net.Interfaces;
using CryptoExchange.Net.Objects;
using CryptoExchange.Net.Objects.Errors;
using CryptoExchange.Net.SharedApis;
using Microsoft.Extensions.Logging;
using OneTrading.Net.Clients.MessageHandlers;
using OneTrading.Net.Enums;
using OneTrading.Net.Interfaces.Clients;
using OneTrading.Net.Objects.Models;
using OneTrading.Net.Objects.Options;
using System.Globalization;

namespace OneTrading.Net.Clients;

/// <inheritdoc />
internal sealed class OneTradingRestClientExchangeApi : RestApiClient<OneTradingEnvironment, OneTradingAuthenticationProvider, HMACCredential>,
    IOneTradingRestClientExchangeApi
{
    #region Statics
    private static readonly RequestDefinitionCache Definitions = new();
    private const string MarketTickerPath = "/v1/market-ticker";
    private const string OrdersPath = "/v1/account/orders";
    private const string DecimalFormat = "0.############################";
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
    private static string FormatTime(DateTime time)
        => time.ToUniversalTime().ToString("yyyy-MM-dd'T'HH:mm:ss.ffffff'Z'", CultureInfo.InvariantCulture);

    private Task<HttpResult<T>> GetAsync<T>(string path, CancellationToken ct, Parameters? parameters = null, bool dynamicPath = false)
    {
        var request = Definitions.GetOrCreate(HttpMethod.Get, BaseAddress, path, OneTradingExchange.RateLimiter.Rest,
            preventCaching: true, cacheDefinition: !dynamicPath);
        return SendAsync<T>(request, parameters, ct);
    }

    private Task<HttpResult<T>> AccountRequestAsync<T>(HttpMethod method, string path, CancellationToken ct,
        Parameters? parameters = null, bool dynamicPath = false)
    {
        // Cancellation is exempt from the account request budget and must not queue behind reads.
        var request = Definitions.GetOrCreate(method, BaseAddress, path, OneTradingExchange.RateLimiter.Account,
            weight: method == HttpMethod.Delete ? 0 : 1, authenticated: true,
            parameterPosition: method == HttpMethod.Post ? HttpMethodParameterPosition.InBody : HttpMethodParameterPosition.InUri,
            preventCaching: true, preventRequestCoalescing: true, cacheDefinition: !dynamicPath);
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

    /// <inheritdoc />
    public Task<HttpResult<OneTradingFundingRate[]>> GetFundingRatesAsync(CancellationToken ct = default)
        => GetAsync<OneTradingFundingRate[]>("/v1/funding-rate", ct);

    /// <inheritdoc />
    public Task<HttpResult<OneTradingFundingCalendar[]>> GetFundingSchedulesAsync(CancellationToken ct = default)
        => GetAsync<OneTradingFundingCalendar[]>("/v1/funding-rate/schedule", ct);

    /// <inheritdoc />
    public Task<HttpResult<OneTradingAccount>> GetBalancesAsync(CancellationToken ct = default)
        => AccountRequestAsync<OneTradingAccount>(HttpMethod.Get, "/v1/account/balances", ct);

    /// <inheritdoc />
    public Task<HttpResult<OneTradingSubAccounts>> GetSubAccountsAsync(CancellationToken ct = default)
        => AccountRequestAsync<OneTradingSubAccounts>(HttpMethod.Get, "/v1/subaccounts", ct);

    /// <inheritdoc />
    public Task<HttpResult<OneTradingTransferResult>> TransferSubAccountBalanceAsync(string sourceAccountId, string destinationAccountId,
        string currency, decimal amount, CancellationToken ct = default)
    {
        var parameters = new Parameters(ParameterSerializationSettings.Default)
        {
            { "source_account_id", sourceAccountId },
            { "destination_account_id", destinationAccountId },
            { "currency", currency },
            { "amount", amount.ToString(DecimalFormat, CultureInfo.InvariantCulture) }
        };
        return AccountRequestAsync<OneTradingTransferResult>(HttpMethod.Post, "/v1/subaccounts/transfers", ct, parameters);
    }

    /// <inheritdoc />
    public Task<HttpResult<OneTradingPositions>> GetOpenPositionsAsync(CancellationToken ct = default)
        => AccountRequestAsync<OneTradingPositions>(HttpMethod.Get, "/v1/account/futures/positions", ct);

    /// <inheritdoc />
    public Task<HttpResult<OneTradingTransactionPage>> GetTransactionsAsync(string? cursor = null, CancellationToken ct = default)
        => AccountRequestAsync<OneTradingTransactionPage>(HttpMethod.Get, "/v1/account/transactions", ct,
            new Parameters(ParameterSerializationSettings.Default)
            {
                { "limit", "1000" },
                { "cursor", cursor }
            });

    /// <inheritdoc />
    public Task<HttpResult<OneTradingTradePage>> GetAccountTradesAsync(DateTime from, DateTime to, string? cursor = null, CancellationToken ct = default)
        => AccountRequestAsync<OneTradingTradePage>(HttpMethod.Get, "/v1/account/trades", ct,
            new Parameters(ParameterSerializationSettings.Default)
            {
                { "from", FormatTime(from) },
                { "to", FormatTime(to) },
                { "order", "ASC" },
                { "max_page_size", "100" },
                { "cursor", cursor }
            });

    /// <inheritdoc />
    public Task<HttpResult<OneTradingTradePage>> GetPositionTradesAsync(string positionId, string? cursor = null, CancellationToken ct = default)
        => AccountRequestAsync<OneTradingTradePage>(HttpMethod.Get, $"/v1/account/futures/positions/{Uri.EscapeDataString(positionId)}/trades", ct,
            new Parameters(ParameterSerializationSettings.Default)
            {
                { "order", "ASC" },
                { "limit", "100" },
                { "cursor", cursor }
            }, dynamicPath: true);

    /// <inheritdoc />
    public Task<HttpResult<OneTradingFundingPaymentPage>> GetFundingPaymentsAsync(DateTime from, DateTime to, string? cursor = null, CancellationToken ct = default)
        => AccountRequestAsync<OneTradingFundingPaymentPage>(HttpMethod.Get, "/v1/account/futures/funding-payments", ct,
            new Parameters(ParameterSerializationSettings.Default)
            {
                { "from", FormatTime(from) },
                { "to", FormatTime(to) },
                { "limit", "200" },
                { "cursor", cursor }
            });

    /// <inheritdoc />
    public Task<HttpResult<OneTradingFees>> GetFeesAsync(CancellationToken ct = default)
        => AccountRequestAsync<OneTradingFees>(HttpMethod.Get, "/v1/account/fees", ct);

    /// <inheritdoc />
    public Task<HttpResult<OneTradingOrderPage>> GetOpenOrdersAsync(string? symbol = null, string? cursor = null, CancellationToken ct = default)
    {
        var parameters = new Parameters(ParameterSerializationSettings.Default)
        {
            { "instrument_code", symbol },
            { "with_just_orders", "true" },
            { "cursor", cursor }
        };
        return AccountRequestAsync<OneTradingOrderPage>(HttpMethod.Get, OrdersPath, ct, parameters);
    }

    /// <inheritdoc />
    public Task<HttpResult<OneTradingOrderDetails>> GetOrderAsync(string orderId, CancellationToken ct = default)
        => AccountRequestAsync<OneTradingOrderDetails>(HttpMethod.Get, $"{OrdersPath}/{Uri.EscapeDataString(orderId)}", ct, dynamicPath: true);

    /// <inheritdoc />
    public Task<HttpResult<OneTradingOrderDetails>> GetOrderByClientIdAsync(string clientOrderId, CancellationToken ct = default)
        => AccountRequestAsync<OneTradingOrderDetails>(HttpMethod.Get, $"{OrdersPath}/client/{Uri.EscapeDataString(clientOrderId)}", ct, dynamicPath: true);

    /// <inheritdoc />
    public Task<HttpResult<OneTradingOrderTrades>> GetOrderTradesAsync(string orderId, CancellationToken ct = default)
        => AccountRequestAsync<OneTradingOrderTrades>(HttpMethod.Get, $"{OrdersPath}/{Uri.EscapeDataString(orderId)}/trades", ct, dynamicPath: true);

    /// <inheritdoc />
    public Task<HttpResult<OneTradingOrderAcknowledgement>> PlaceLimitOrderAsync(string symbol, OneTradingOrderSide side,
        decimal quantity, decimal price, OneTradingTimeInForce timeInForce, string? clientOrderId = null, CancellationToken ct = default)
    {
        // Avoid trailing zeros beyond the market's allowed scale and scientific notation for small quantities.
        var parameters = new Parameters(ParameterSerializationSettings.Default)
        {
            { "instrument_code", symbol },
            { "type", "LIMIT" },
            { "side", side },
            { "amount", quantity.ToString(DecimalFormat, CultureInfo.InvariantCulture) },
            { "price", price.ToString(DecimalFormat, CultureInfo.InvariantCulture) },
            { "time_in_force", timeInForce },
            { "client_id", clientOrderId }
        };
        return AccountRequestAsync<OneTradingOrderAcknowledgement>(HttpMethod.Post, OrdersPath, ct, parameters);
    }

    /// <inheritdoc />
    public Task<HttpResult<OneTradingOrderAcknowledgement>> CancelOrderAsync(string symbol, string orderId, CancellationToken ct = default)
    {
        var parameters = new Parameters(ParameterSerializationSettings.Default) { { "instrument_code", symbol } };
        return AccountRequestAsync<OneTradingOrderAcknowledgement>(HttpMethod.Delete, $"{OrdersPath}/{Guid.Parse(orderId):D}", ct, parameters, dynamicPath: true);
    }
    #endregion
}
