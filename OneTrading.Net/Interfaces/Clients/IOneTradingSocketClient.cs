using CryptoExchange.Net.Authentication;
using CryptoExchange.Net.Interfaces.Clients;

namespace OneTrading.Net.Interfaces.Clients;

/// <summary>
/// Provides the public streams described in the <see href="https://docs.onetrading.com/docs/exchange/websocket">WebSocket API</see>.
/// </summary>
public interface IOneTradingSocketClient : ISocketClient<HMACCredential>
{
    /// <summary>
    /// Gets the public market data channels.
    /// </summary>
    IOneTradingSocketClientExchangeApi ExchangeApi { get; }
}
