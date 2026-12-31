using CryptoExchange.Net.Authentication;
using CryptoExchange.Net.Clients;
using CryptoExchange.Net.Converters.MessageParsing.DynamicConverters;
using CryptoExchange.Net.Converters.SystemTextJson;
using CryptoExchange.Net.Interfaces;
using CryptoExchange.Net.Objects;
using CryptoExchange.Net.Objects.Errors;
using CryptoExchange.Net.Objects.Sockets;
using CryptoExchange.Net.SharedApis;
using CryptoExchange.Net.Sockets.Default;
using CryptoExchange.Net.Sockets.Default.Routing;
using Microsoft.Extensions.Logging;
using OneTrading.Net.Clients.MessageHandlers;
using OneTrading.Net.Interfaces.Clients;
using OneTrading.Net.Objects.Models;
using OneTrading.Net.Objects.Options;
using OneTrading.Net.Objects.Socket;
using System.Net.WebSockets;

namespace OneTrading.Net.Clients;

/// <inheritdoc />
internal sealed class OneTradingSocketClientExchangeApi : SocketApiClient<OneTradingEnvironment, OneTradingAuthenticationProvider, HMACCredential>,
    IOneTradingSocketClientExchangeApi
{
    #region Statics
    private const string Trades = "PRICE_TICKS";
    private const string Book = "BOOK_TICKER";
    private const string BookSnapshot = "BOOK_TICKER_SNAPSHOT";
    private const string Mark = "MARK_PRICE";
    private const string Trading = "TRADING";
    private const string Depth = "ORDER_BOOK";
    #endregion

    #region Properties
    /// <inheritdoc />
    protected override ErrorMapping ErrorMapping => OneTradingErrors.SocketErrors;
    #endregion

    #region Constructors
    /// <summary>
    /// Creates the streaming API using the configured market data endpoint.
    /// </summary>
    internal OneTradingSocketClientExchangeApi(ILoggerFactory? loggerFactory, OneTradingSocketOptions options)
        : base(loggerFactory, OneTradingExchange.ExchangeName, options.Environment.SocketBaseAddress, options, options.ExchangeOptions)
    {
        RateLimiter = OneTradingExchange.RateLimiter.Socket;
    }
    #endregion

    #region Methods
    private static string[] GetInstrumentCodes(IEnumerable<string> symbols)
    {
        var codes = symbols.Distinct(StringComparer.Ordinal).ToArray();
        if (codes.Length == 0 || Array.Exists(codes, string.IsNullOrWhiteSpace))
            throw new ArgumentException("Supply at least one instrument and no blank instrument codes.", nameof(symbols));
        return codes;
    }

    private CallResult Publish<T>(Action<DataEvent<T>> handler, string channel, string symbol, T data,
        DateTime receiveTime, string? originalData, DateTime timestamp, SocketUpdateType updateType)
    {
        // A cached book can predate the subscription. Only live updates estimate clock skew.
        if (updateType == SocketUpdateType.Update)
            UpdateTimeOffset(timestamp);

        handler(new DataEvent<T>(OneTradingExchange.ExchangeName, data, receiveTime, originalData)
            .WithStreamId(channel)
            .WithSymbol(symbol)
            .WithUpdateType(updateType)
            .WithDataTimestamp(timestamp, GetTimeOffset()));
        return CallResult.Ok();
    }

    /// <inheritdoc />
    protected override IMessageSerializer CreateSerializer()
        => new SystemTextJsonMessageSerializer(OneTradingSocketMessageHandler.SerializerSettings);

    /// <inheritdoc />
    protected override OneTradingAuthenticationProvider CreateAuthenticationProvider(HMACCredential credentials)
        => new(credentials);

    /// <inheritdoc />
    protected override bool SubscriptionsAreCompatible(Subscription existingSubscription, Subscription newSubscriptions)
        // UNSUBSCRIBE removes the whole channel. Keep each batch isolated even if a configured connection cap is reached.
        => !existingSubscription.UserSubscription;

    /// <inheritdoc />
    protected override bool HandleUnhandledMessage(SocketConnection connection, string typeIdentifier, ReadOnlySpan<byte> data)
        // HEARTBEAT needs no application reply. CEN handles native WebSocket keep-alive and pong timeouts.
        => typeIdentifier == "HEARTBEAT";

    /// <inheritdoc />
    public override ISocketMessageHandler CreateMessageConverter(WebSocketMessageType messageType)
        => new OneTradingSocketMessageHandler();

    /// <inheritdoc />
    public override string FormatSymbol(string baseAsset, string quoteAsset, TradingMode tradingMode, DateTime? deliverDate = null)
        => OneTradingExchange.FormatSymbol(baseAsset, quoteAsset, tradingMode, deliverDate);

    /// <inheritdoc />
    public Task<WebSocketResult<UpdateSubscription>> SubscribeToTradeUpdatesAsync(IEnumerable<string> symbols,
        Action<DataEvent<OneTradingTrade[]>> handler, CancellationToken ct = default)
    {
        var codes = GetInstrumentCodes(symbols);
        var routes = new MessageRoute[codes.Length * 2];
        for (var i = 0; i < codes.Length; i++)
        {
            routes[2 * i] = MessageRoute.CreateForEvent<OneTradingTradeHistory>("PRICE_TICK_HISTORY", codes[i], OnHistory);
            routes[2 * i + 1] = MessageRoute.CreateForEvent<OneTradingTrade>("PRICE_TICK", codes[i], OnTrade);
        }
        return SubscribeAsync(new OneTradingSubscription(_logger, Trades, codes, MessageRouter.Create(routes)), ct);

        // Keep transmission time separate from the (possibly much older) execution times in the history.
        CallResult OnHistory(SocketConnection connection, DateTime received, string? original, OneTradingTradeHistory message)
            => Publish(handler, Trades, message.Symbol, message.History, received, original, message.Timestamp, SocketUpdateType.Snapshot);

        CallResult OnTrade(SocketConnection connection, DateTime received, string? original, OneTradingTrade trade)
            => Publish(handler, Trades, trade.Symbol, [trade], received, original, trade.Timestamp, SocketUpdateType.Update);
    }

    /// <inheritdoc />
    public Task<WebSocketResult<UpdateSubscription>> SubscribeToBookTickerUpdatesAsync(IEnumerable<string> symbols,
        Action<DataEvent<OneTradingBookTicker>> handler, CancellationToken ct = default)
    {
        var codes = GetInstrumentCodes(symbols);
        var router = MessageRouter.CreateForEvent<OneTradingSocketUpdate<OneTradingBookTicker>>(
            [BookSnapshot, "BOOK_TICK"], codes, (_, received, original, message) =>
                Publish(handler, Book, message.Symbol, message.Data, received, original, message.Timestamp,
                    message.Type == BookSnapshot ? SocketUpdateType.Snapshot : SocketUpdateType.Update));
        return SubscribeAsync(new OneTradingSubscription(_logger, Book, codes, router), ct);
    }

    /// <inheritdoc />
    public Task<WebSocketResult<UpdateSubscription>> SubscribeToMarkPriceUpdatesAsync(Action<DataEvent<OneTradingMarkPrice>> handler,
        CancellationToken ct = default)
    {
        var router = MessageRouter.CreateForEvent<OneTradingSocketUpdate<OneTradingMarkPrice>>(
            "MARK_PRICE_UPDATE", (_, received, original, message) =>
                Publish(handler, Mark, message.Symbol, message.Data, received, original, message.Timestamp, SocketUpdateType.Update));
        return SubscribeAsync(new OneTradingSubscription(_logger, Mark, null, router), ct);
    }

    /// <inheritdoc />
    public Task<WebSocketResult<UpdateSubscription>> SubscribeToOrderBookUpdatesAsync(string symbol,
        Action<DataEvent<OneTradingDepth>> handler, CancellationToken ct = default)
    {
        var codes = GetInstrumentCodes([symbol]);
        var router = MessageRouter.CreateForEvent<OneTradingDepth>(["ORDER_BOOK_SNAPSHOT", "ORDER_BOOK_UPDATE"], codes,
            (_, received, original, message) => Publish(handler, Depth, message.Symbol, message, received, original,
                message.Timestamp, message.Type == "ORDER_BOOK_SNAPSHOT" ? SocketUpdateType.Snapshot : SocketUpdateType.Update));
        return SubscribeAsync(new OneTradingSubscription(_logger, Depth, codes, router), ct);
    }

    /// <inheritdoc />
    public Task<WebSocketResult<UpdateSubscription>> SubscribeToTradingUpdatesAsync(Action<DataEvent<OneTradingOrderUpdate>> orders,
        Action<DataEvent<OneTradingAccountUpdate>> account, CancellationToken ct = default)
    {
        var router = MessageRouter.Create(
            MessageRoute.CreateForEvent<OneTradingOrderUpdate>("ORDER", (_, received, original, message) =>
                Publish(orders, Trading, message.Symbol, message, received, original, message.Timestamp, SocketUpdateType.Update)),
            MessageRoute.CreateForEvent<OneTradingAccountUpdate>("MARGIN_UPDATE", OnAccount),
            MessageRoute.CreateForEvent<OneTradingAccountUpdate>("SETTLEMENT", OnAccount),
            MessageRoute.CreateForEvent<OneTradingAccountUpdate>("FUNDING_PAYMENT", OnAccount),
            MessageRoute.CreateForEvent<OneTradingAccountUpdate>("BALANCE_ADJUSTMENT", OnAccount));
        return SubscribeAsync(new OneTradingSubscription(_logger, Trading, null, router, authenticated: true), ct);

        CallResult OnAccount(SocketConnection connection, DateTime received, string? original, OneTradingAccountUpdate message)
        {
            var update = new DataEvent<OneTradingAccountUpdate>(OneTradingExchange.ExchangeName, message, received, original)
                .WithStreamId(Trading).WithUpdateType(SocketUpdateType.Update);
            if (message.Timestamp is { } timestamp)
                update.WithDataTimestamp(timestamp, GetTimeOffset());
            account(update);
            return CallResult.Ok();
        }
    }
    #endregion
}
