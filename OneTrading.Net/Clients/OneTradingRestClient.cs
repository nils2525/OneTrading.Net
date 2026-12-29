using CryptoExchange.Net.Authentication;
using CryptoExchange.Net.Clients;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using OneTrading.Net.Interfaces.Clients;
using OneTrading.Net.Objects.Options;

namespace OneTrading.Net.Clients;

/// <inheritdoc />
public sealed class OneTradingRestClient : BaseRestClient<OneTradingEnvironment, HMACCredential>, IOneTradingRestClient
{
    /// <inheritdoc />
    public IOneTradingRestClientExchangeApi ExchangeApi { get; }

    /// <summary>
    /// Creates a REST client with optional custom settings.
    /// </summary>
    public OneTradingRestClient(Action<OneTradingRestOptions>? optionsDelegate = null)
        : this(null, Options.Create(ApplyOptionsDelegate(optionsDelegate)))
    { }

    /// <summary>
    /// Creates a REST client with the configured HTTP transport.
    /// </summary>
    public OneTradingRestClient(HttpClient? httpClient, IOptions<OneTradingRestOptions> options, ILoggerFactory? loggerFactory = null)
        : base(loggerFactory, OneTradingExchange.ExchangeName)
    {
        Initialize(options.Value);
        ExchangeApi = AddApiClient(new OneTradingRestClientExchangeApi(loggerFactory, httpClient, options.Value));
    }
}
