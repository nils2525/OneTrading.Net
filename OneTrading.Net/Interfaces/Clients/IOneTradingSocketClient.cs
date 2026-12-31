using CryptoExchange.Net.Authentication;
using CryptoExchange.Net.Interfaces.Clients;

namespace OneTrading.Net.Interfaces.Clients;

/// <summary>
/// Provides the streams described in the <see href="https://docs.onetrading.com/docs/exchange/websocket">WebSocket API</see>.
/// </summary>
public interface IOneTradingSocketClient : ISocketClient<HMACCredential>
{
    /// <summary>
    /// Gets the market data and trading channels.
    /// </summary>
    IOneTradingSocketClientExchangeApi ExchangeApi { get; }
}
