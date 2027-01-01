using CryptoExchange.Net.Authentication;
using CryptoExchange.Net.Interfaces.Clients;
using CryptoExchange.Net.Objects;
using OneTrading.Net.Enums;
using OneTrading.Net.Objects.Models;

namespace OneTrading.Net.Interfaces.Clients;

/// <summary>
/// Queries One Trading market data and provides authenticated trading operations.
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

    /// <summary>
    /// Gets the <see href="https://docs.onetrading.com/docs/exchange/rest/futures/current-funding-rate">preliminary rates</see> for active futures.
    /// </summary>
    Task<HttpResult<OneTradingFundingRate[]>> GetFundingRatesAsync(CancellationToken ct = default);

    /// <summary>
    /// Gets the <see href="https://docs.onetrading.com/docs/exchange/rest/futures/funding-schedule">funding schedules</see> for all futures.
    /// </summary>
    Task<HttpResult<OneTradingFundingCalendar[]>> GetFundingSchedulesAsync(CancellationToken ct = default);

    /// <summary>
    /// <see href="https://docs.onetrading.com/docs/exchange/rest/trading/balances">Reads wallet balances and margin totals</see>.
    /// </summary>
    Task<HttpResult<OneTradingAccount>> GetBalancesAsync(CancellationToken ct = default);

    /// <summary>
    /// Lists the <see href="https://docs.onetrading.com/docs/exchange/rest/trading/subaccounts">holder and its accounts</see>.
    /// </summary>
    Task<HttpResult<OneTradingSubAccounts>> GetSubAccountsAsync(CancellationToken ct = default);

    /// <summary>
    /// <see href="https://docs.onetrading.com/docs/exchange/rest/funding/transfer-subaccount-balance">Transfers funds</see> between two accounts belonging to the authenticated holder.
    /// </summary>
    Task<HttpResult<OneTradingTransferResult>> TransferSubAccountBalanceAsync(string sourceAccountId, string destinationAccountId,
        string currency, decimal amount, CancellationToken ct = default);

    /// <summary>
    /// <see href="https://docs.onetrading.com/docs/exchange/rest/futures/get-futures-open-positions">Reads all open futures positions</see>.
    /// </summary>
    Task<HttpResult<OneTradingPositions>> GetOpenPositionsAsync(CancellationToken ct = default);

    /// <summary>
    /// Reads <see href="https://docs.onetrading.com/docs/exchange/rest/funding/get-transactions">wallet transactions by request time</see>.
    /// </summary>
    Task<HttpResult<OneTradingTransactionPage>> GetTransactionsAsync(string? cursor = null, CancellationToken ct = default);

    /// <summary>
    /// Reads <see href="https://docs.onetrading.com/docs/exchange/rest/trading/get-trades">executions in ascending order for up to 30 days, excluding the upper bound</see>.
    /// </summary>
    Task<HttpResult<OneTradingTradePage>> GetAccountTradesAsync(DateTime from, DateTime to, string? cursor = null, CancellationToken ct = default);

    /// <summary>
    /// Reads <see href="https://docs.onetrading.com/docs/exchange/rest/futures/position-trades">executions for one position in ascending order</see>.
    /// </summary>
    Task<HttpResult<OneTradingTradePage>> GetPositionTradesAsync(string positionId, string? cursor = null, CancellationToken ct = default);

    /// <summary>
    /// Reads <see href="https://docs.onetrading.com/docs/exchange/rest/futures/funding-payments">funding payments for up to 92 days, excluding the upper bound</see>.
    /// </summary>
    Task<HttpResult<OneTradingFundingPaymentPage>> GetFundingPaymentsAsync(DateTime from, DateTime to, string? cursor = null, CancellationToken ct = default);

    /// <summary>
    /// <see href="https://docs.onetrading.com/docs/exchange/rest/trading/fees">Reads effective fees by product</see>.
    /// </summary>
    Task<HttpResult<OneTradingFees>> GetFeesAsync(CancellationToken ct = default);

    /// <summary>
    /// <see href="https://docs.onetrading.com/docs/exchange/rest/trading/get-orders">Reads one page of open orders without fills</see>.
    /// </summary>
    Task<HttpResult<OneTradingOrderPage>> GetOpenOrdersAsync(string? symbol = null, string? cursor = null, CancellationToken ct = default);

    /// <summary>
    /// <see href="https://docs.onetrading.com/docs/exchange/rest/trading/get-order-by-order-id">Looks up recent order activity by exchange ID</see>.
    /// </summary>
    Task<HttpResult<OneTradingOrderDetails>> GetOrderAsync(string orderId, CancellationToken ct = default);

    /// <summary>
    /// <see href="https://docs.onetrading.com/docs/exchange/rest/trading/get-order-by-client-id">Looks up recent order activity by client ID</see>.
    /// </summary>
    Task<HttpResult<OneTradingOrderDetails>> GetOrderByClientIdAsync(string clientOrderId, CancellationToken ct = default);

    /// <summary>
    /// <see href="https://docs.onetrading.com/docs/exchange/rest/trading/get-trades-for-order">Reads all executions for an order</see>.
    /// </summary>
    Task<HttpResult<OneTradingOrderTrades>> GetOrderTradesAsync(string orderId, CancellationToken ct = default);

    /// <summary>
    /// <see href="https://docs.onetrading.com/docs/exchange/rest/trading/create-order">Places a limit order with an optional UUID v4 client ID</see>.
    /// </summary>
    Task<HttpResult<OneTradingOrderAcknowledgement>> PlaceLimitOrderAsync(string symbol, OneTradingOrderSide side,
        decimal quantity, decimal price, OneTradingTimeInForce timeInForce, string? clientOrderId = null, CancellationToken ct = default);

    /// <summary>
    /// <see href="https://docs.onetrading.com/docs/exchange/rest/trading/cancel-order-by-order-id">Requests cancellation on the specified instrument</see>.
    /// </summary>
    Task<HttpResult<OneTradingOrderAcknowledgement>> CancelOrderAsync(string symbol, string orderId, CancellationToken ct = default);
}
