using CryptoExchange.Net;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using OneTrading.Net.Clients;
using OneTrading.Net.Interfaces.Clients;
using OneTrading.Net.Objects.Options;

namespace Microsoft.Extensions.DependencyInjection;

/// <summary>
/// Registers native One Trading market data and trading clients.
/// </summary>
public static class OneTradingServiceCollectionExtensions
{
    /// <summary>
    /// Configures both transports and their user-scoped client provider.
    /// </summary>
    public static IServiceCollection AddOneTrading(this IServiceCollection services, Action<OneTradingOptions>? configure = null)
    {
        var options = OneTradingOptions.Create(configure);
        services.AddSingleton(Options.Options.Create(options));
        services.AddSingleton(Options.Options.Create(options.Rest));
        services.AddSingleton(Options.Options.Create(options.Socket));
        services.AddHttpClient<IOneTradingRestClient, OneTradingRestClient>((client, provider) =>
        {
            var rest = provider.GetRequiredService<IOptions<OneTradingRestOptions>>();
            client.Timeout = rest.Value.RequestTimeout;
            return new OneTradingRestClient(client, rest, provider.GetRequiredService<ILoggerFactory>());
        }).ConfigurePrimaryHttpMessageHandler(provider =>
            LibraryHelpers.CreateHttpClientMessageHandler(provider.GetRequiredService<IOptions<OneTradingRestOptions>>().Value))
            .SetHandlerLifetime(Timeout.InfiniteTimeSpan);
        services.Add(new ServiceDescriptor(typeof(IOneTradingSocketClient),
            provider => new OneTradingSocketClient(provider.GetRequiredService<IOptions<OneTradingSocketOptions>>(), provider.GetRequiredService<ILoggerFactory>()),
            options.SocketClientLifeTime ?? ServiceLifetime.Singleton));
        services.AddSingleton<IOneTradingUserClientProvider>(provider => new OneTradingUserClientProvider(
            provider.GetRequiredService<IHttpClientFactory>().CreateClient(nameof(IOneTradingRestClient)),
            provider.GetRequiredService<ILoggerFactory>(),
            provider.GetRequiredService<IOptions<OneTradingRestOptions>>(),
            provider.GetRequiredService<IOptions<OneTradingSocketOptions>>()));
        return services;
    }
}
