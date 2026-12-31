using CryptoExchange.Net.Authentication;
using CryptoExchange.Net.Interfaces.Clients;
using CryptoExchange.Net.Objects;
using CryptoExchange.Net.Objects.Sockets;
using OneTrading.Net.Objects.Models;
using OneTrading.Net.Objects.Socket;

namespace OneTrading.Net.Interfaces.Clients;

/// <summary>
/// Provides subscriptions to the One Trading spot and futures markets.
/// </summary>
public interface IOneTradingSocketClientExchangeApi : ISocketApiClient<HMACCredential>
{
    /// <summary>
    /// Subscribes to <see href="https://docs.onetrading.com/docs/exchange/websocket/price-ticks/subscribe-price-ticks">PRICE_TICKS</see>
    /// for the requested instruments. Each <see href="https://docs.onetrading.com/docs/exchange/websocket/price-ticks/price-ticks">history</see>
    /// is delivered oldest first as a snapshot, followed by individual executions.
    /// </summary>
    Task<WebSocketResult<UpdateSubscription>> SubscribeToTradeUpdatesAsync(IEnumerable<string> symbols,
        Action<DataEvent<OneTradingTrade[]>> handler, CancellationToken ct = default);

    /// <summary>
    /// Subscribes to <see href="https://docs.onetrading.com/docs/exchange/websocket/book-ticker/subscribe-book-ticker">BOOK_TICKER</see>
    /// for the initial best prices and each <see href="https://docs.onetrading.com/docs/exchange/websocket/book-ticker/book-ticker-updates">change</see>.
    /// </summary>
    Task<WebSocketResult<UpdateSubscription>> SubscribeToBookTickerUpdatesAsync(IEnumerable<string> symbols,
        Action<DataEvent<OneTradingBookTicker>> handler, CancellationToken ct = default);

    /// <summary>
    /// Subscribes to <see href="https://docs.onetrading.com/docs/exchange/websocket/mark-price/subscribe-mark-price">MARK_PRICE</see>
    /// for all futures instruments, including the index price when available.
    /// </summary>
    Task<WebSocketResult<UpdateSubscription>> SubscribeToMarkPriceUpdatesAsync(Action<DataEvent<OneTradingMarkPrice>> handler,
        CancellationToken ct = default);

    /// <summary>
    /// Subscribes to the <see href="https://docs.onetrading.com/docs/exchange/websocket/order-book/subscribe-order-book">order book</see>
    /// and its <see href="https://docs.onetrading.com/docs/exchange/websocket/order-book/order-book-updates">incremental updates</see>.
    /// </summary>
    Task<WebSocketResult<UpdateSubscription>> SubscribeToOrderBookUpdatesAsync(string symbol, Action<DataEvent<OneTradingDepth>> handler,
        CancellationToken ct = default);

    /// <summary>
    /// Subscribes to <see href="https://docs.onetrading.com/docs/exchange/websocket/trading/subscribe-trading">TRADING</see>
    /// for account-wide <see href="https://docs.onetrading.com/docs/exchange/websocket/trading/trading-events">orders and balance changes</see>.
    /// </summary>
    Task<WebSocketResult<UpdateSubscription>> SubscribeToTradingUpdatesAsync(Action<DataEvent<OneTradingOrderUpdate>> orders,
        Action<DataEvent<OneTradingAccountUpdate>> account, CancellationToken ct = default);
}
