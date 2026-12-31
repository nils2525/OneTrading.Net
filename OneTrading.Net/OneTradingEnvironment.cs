using CryptoExchange.Net.Objects;

namespace OneTrading.Net;

/// <summary>
/// Identifies the REST and WebSocket endpoints of a One Trading environment.
/// </summary>
public sealed class OneTradingEnvironment : TradeEnvironment
{
    /// <summary>
    /// Gets the public endpoints listed at <see href="https://docs.onetrading.com/docs/exchange"/>.
    /// </summary>
    public static OneTradingEnvironment Live { get; } = new(TradeEnvironmentNames.Live, "https://api.onetrading.com/fast", "wss://streams.fast.onetrading.com");

    /// <summary>
    /// Gets the base URL including the exchange API prefix.
    /// </summary>
    public string RestBaseAddress { get; }

    /// <summary>
    /// Gets the shared streaming URL for public and private channels.
    /// </summary>
    public string SocketBaseAddress { get; }

    private OneTradingEnvironment(string name, string restAddress, string socketAddress) : base(name)
    {
        RestBaseAddress = restAddress;
        SocketBaseAddress = socketAddress;
    }

    /// <summary>
    /// Creates an environment with caller-supplied endpoints for local protocol tests.
    /// </summary>
    public static OneTradingEnvironment CreateCustom(string name, string restAddress, string socketAddress)
        => new(name, restAddress, socketAddress);
}
