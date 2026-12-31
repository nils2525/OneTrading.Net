using CryptoExchange.Net.Sockets;
using CryptoExchange.Net.Sockets.Default;
using CryptoExchange.Net.Sockets.Default.Routing;
using Microsoft.Extensions.Logging;

namespace OneTrading.Net.Objects.Socket;

/// <summary>
/// Owns the complete instrument batch of one channel for subscribe, reconnect and unsubscribe.
/// </summary>
internal sealed class OneTradingSubscription : Subscription
{
    private readonly OneTradingSocketChannel _channel;

    /// <summary>
    /// Creates a channel subscription and requests a fresh login on private connections.
    /// </summary>
    internal OneTradingSubscription(ILogger logger, string name, string[]? symbols, MessageRouter router, bool authenticated = false)
        : base(logger, authenticated)
    {
        _channel = new OneTradingSocketChannel(name, symbols);
        IndividualSubscriptionCount = symbols?.Length ?? 1;
        MessageRouter = router;
    }

    /// <inheritdoc />
    protected override Query GetSubQuery(SocketConnection connection) => new OneTradingSocketQuery(_channel, subscribe: true);

    /// <inheritdoc />
    protected override Query GetUnsubQuery(SocketConnection connection) => new OneTradingSocketQuery(_channel, subscribe: false);
}
