using CryptoExchange.Net.Authentication;
using CryptoExchange.Net.Clients;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using OneTrading.Net.Interfaces.Clients;
using OneTrading.Net.Objects.Options;

namespace OneTrading.Net.Clients;

/// <summary>
/// Streams market data and account events from <see href="https://docs.onetrading.com/docs/exchange/websocket">One Trading</see>.
/// </summary>
public sealed class OneTradingSocketClient : BaseSocketClient<OneTradingEnvironment, HMACCredential>, IOneTradingSocketClient
{
    /// <inheritdoc />
    public IOneTradingSocketClientExchangeApi ExchangeApi { get; }

    /// <summary>
    /// Creates a socket client and applies any custom settings.
    /// </summary>
    public OneTradingSocketClient(Action<OneTradingSocketOptions>? configure = null)
        : this(Options.Create(ApplyOptionsDelegate(configure))) { }

    /// <summary>
    /// Creates a socket client with the supplied options and logging.
    /// </summary>
    public OneTradingSocketClient(IOptions<OneTradingSocketOptions> options, ILoggerFactory? loggerFactory = null)
        : base(loggerFactory, OneTradingExchange.ExchangeName)
    {
        Initialize(options.Value);
        ExchangeApi = AddApiClient(new OneTradingSocketClientExchangeApi(loggerFactory, options.Value));
    }
}
