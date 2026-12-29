using CryptoExchange.Net.Objects.Errors;

namespace OneTrading.Net;

/// <summary>
/// Preserves native errors for the caller's configured error mappings.
/// </summary>
internal static class OneTradingErrors
{
    /// <summary>
    /// Gets the REST error mapping.
    /// </summary>
    internal static ErrorMapping RestErrors { get; } = new([]);

    /// <summary>
    /// Gets the streaming error mapping.
    /// </summary>
    internal static ErrorMapping SocketErrors { get; } = new([]);
}
