using CryptoExchange.Net.Authentication;
using CryptoExchange.Net.Clients;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using OneTrading.Net.Interfaces.Clients;
using OneTrading.Net.Objects.Options;

namespace OneTrading.Net.Clients;

/// <summary>
/// Creates user-scoped clients with the same transport settings as the public clients.
/// </summary>
internal sealed class OneTradingUserClientProvider(
    HttpClient httpClient, ILoggerFactory loggerFactory, IOptions<OneTradingRestOptions> restOptions, IOptions<OneTradingSocketOptions> socketOptions)
    : UserClientProvider<IOneTradingRestClient, IOneTradingSocketClient, OneTradingRestOptions, OneTradingSocketOptions, HMACCredential, OneTradingEnvironment>(
        httpClient, loggerFactory, restOptions, socketOptions), IOneTradingUserClientProvider
{
    /// <inheritdoc />
    public override string ExchangeName => OneTradingExchange.ExchangeName;

    /// <inheritdoc />
    protected override IOneTradingRestClient ConstructRestClient(HttpClient client, ILoggerFactory? loggerFactory, IOptions<OneTradingRestOptions> options)
        => new OneTradingRestClient(client, options, loggerFactory);

    /// <inheritdoc />
    protected override IOneTradingSocketClient ConstructSocketClient(ILoggerFactory? loggerFactory, IOptions<OneTradingSocketOptions> options)
        => new OneTradingSocketClient(options, loggerFactory);
}
