using CryptoExchange.Net.Authentication;
using CryptoExchange.Net.Clients;
using CryptoExchange.Net.Objects;

namespace OneTrading.Net;

/// <summary>
/// Keeps credentials off all public market data requests, including on user-scoped clients.
/// </summary>
internal sealed class OneTradingAuthenticationProvider(HMACCredential credentials)
    : AuthenticationProvider<HMACCredential, HMACCredential>(credentials, credentials)
{
    /// <inheritdoc />
    public override void ProcessRequest(RestApiClient apiClient, RestRequestConfiguration requestConfig)
    {
        if (requestConfig.RequestDefinition.Authenticated)
            throw new NotSupportedException("OneTrading.Net supports public market data only.");
    }
}
