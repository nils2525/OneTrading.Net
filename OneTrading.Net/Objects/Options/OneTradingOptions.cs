using CryptoExchange.Net.Authentication;
using CryptoExchange.Net.Objects.Options;

namespace OneTrading.Net.Objects.Options;

/// <summary>
/// Configures the One Trading clients registered with dependency injection.
/// </summary>
public sealed class OneTradingOptions : LibraryOptions<OneTradingRestOptions, OneTradingSocketOptions, HMACCredential, OneTradingEnvironment>
{
    /// <summary>
    /// Applies common options unless the corresponding client has its own override.
    /// </summary>
    internal static OneTradingOptions Create(Action<OneTradingOptions>? configure)
    {
        var options = new OneTradingOptions();
        options.Rest.Environment = null!;
        options.Socket.Environment = null!;
        configure?.Invoke(options);
        options.Rest.Environment ??= options.Environment ?? OneTradingEnvironment.Live;
        options.Socket.Environment ??= options.Environment ?? OneTradingEnvironment.Live;
        options.Rest.ApiCredentials ??= options.ApiCredentials;
        options.Socket.ApiCredentials ??= options.ApiCredentials;
        return options;
    }
}
