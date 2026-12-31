using CryptoExchange.Net.Objects;
using CryptoExchange.Net.Sockets;
using CryptoExchange.Net.Sockets.Default;
using CryptoExchange.Net.Sockets.Default.Routing;

namespace OneTrading.Net.Objects.Socket;

/// <summary>
/// Matches the <see href="https://docs.onetrading.com/docs/exchange/websocket/connection/authenticate">login</see>
/// reply before the first private subscription on each connection.
/// </summary>
internal sealed class OneTradingLoginQuery : Query<OneTradingSocketResponse>
{
    /// <summary>
    /// Creates a single-use login with the current signature.
    /// </summary>
    internal OneTradingLoginQuery(string token)
        : base(new Dictionary<string, string>
        {
            ["type"] = "AUTHENTICATE",
            ["api_token"] = token
        }, authenticated: false)
    {
        MessageRouter = MessageRouter.CreateForQuery<OneTradingSocketResponse>(["AUTHENTICATED", OneTradingSocketQuery.SubscriptionError], HandleReply);
    }

    private static CallResult<OneTradingSocketResponse> HandleReply(SocketConnection connection, DateTime receiveTime,
        string? originalData, OneTradingSocketResponse response)
    {
        if (response.Error is { } error)
            return CallResult<OneTradingSocketResponse>.Fail(new ServerError(error, connection.ApiClient.GetErrorInfo(error, error)));

        return CallResult<OneTradingSocketResponse>.Ok(response, originalData);
    }
}
