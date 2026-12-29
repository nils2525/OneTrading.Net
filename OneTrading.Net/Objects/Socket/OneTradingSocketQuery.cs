using CryptoExchange.Net.Objects;
using CryptoExchange.Net.Sockets;
using CryptoExchange.Net.Sockets.Default;
using CryptoExchange.Net.Sockets.Default.Routing;

namespace OneTrading.Net.Objects.Socket;

/// <summary>
/// Matches the single acknowledgement of a subscription batch. One Trading does not echo request IDs.
/// </summary>
internal sealed class OneTradingSocketQuery : Query<OneTradingSocketResponse>
{
    #region Statics
    private const string Subscribed = "SUBSCRIPTIONS";
    private const string Unsubscribed = "UNSUBSCRIBED";
    private const string UnsubscribeError = "UNSUBSCRIBE_ERROR";

    /// <summary>
    /// Identifies an untyped subscription rejection in the message router.
    /// </summary>
    internal const string SubscriptionError = "error";
    #endregion

    #region Fields
    private readonly OneTradingSocketChannel _channel;
    #endregion

    #region Constructors
    /// <summary>
    /// Creates a <see href="https://docs.onetrading.com/docs/exchange/websocket/connection/subscribe">subscribe</see>
    /// or <see href="https://docs.onetrading.com/docs/exchange/websocket/connection/unsubscribe">unsubscribe</see> request.
    /// </summary>
    internal OneTradingSocketQuery(OneTradingSocketChannel channel, bool subscribe)
        : base(subscribe
            ? new OneTradingSocketRequest<OneTradingSocketChannel>("SUBSCRIBE", [channel])
            : new OneTradingSocketRequest<string>("UNSUBSCRIBE", [channel.Name]), authenticated: false)
    {
        _channel = channel;
        string[] types = subscribe ? [Subscribed, SubscriptionError] : [Unsubscribed, UnsubscribeError];
        MessageRouter = MessageRouter.CreateForQuery<OneTradingSocketResponse>(types, HandleReply);
    }
    #endregion

    #region Methods
    private bool MatchesChannel(OneTradingSocketResponse message)
    {
        if (message.Type == Unsubscribed)
            return message.Channel == _channel.Name;

        if (message.Channels is not [var confirmed] || confirmed.Name != _channel.Name)
            return false;

        // The confirmation may omit instrument_codes. When present it must cover the whole explicit request.
        return _channel.Symbols == null || confirmed.Symbols == null ||
            new HashSet<string>(_channel.Symbols, StringComparer.Ordinal).SetEquals(confirmed.Symbols);
    }

    private CallResult<OneTradingSocketResponse> HandleReply(SocketConnection connection, DateTime receiveTime,
        string? originalData, OneTradingSocketResponse message)
    {
        if (message.Error != null || message.Type == UnsubscribeError)
        {
            var code = message.Error ?? UnsubscribeError;
            var detail = message.InvalidInstruments is { Length: > 0 } instruments
                ? $"{code} ({string.Join(", ", instruments)})"
                : code;
            return CallResult<OneTradingSocketResponse>.Fail(new ServerError(code, connection.ApiClient.GetErrorInfo(code, detail)), originalData);
        }

        if (!MatchesChannel(message))
            return CallResult<OneTradingSocketResponse>.Fail(new DeserializeError($"Unexpected confirmation for {_channel.Name}."), originalData);

        return CallResult<OneTradingSocketResponse>.Ok(message, originalData);
    }
    #endregion
}
