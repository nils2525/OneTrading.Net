using CryptoExchange.Net.Authentication;
using CryptoExchange.Net.Interfaces;

namespace OneTrading.Net.Interfaces.Clients;

/// <summary>
/// Provides separately owned One Trading clients for a given user.
/// </summary>
public interface IOneTradingUserClientProvider : IExchangeService
{
    /// <summary>
    /// Gets or creates the user's REST client.
    /// </summary>
    IOneTradingRestClient GetRestClient(string userIdentifier, HMACCredential? credentials = null, OneTradingEnvironment? environment = null);

    /// <summary>
    /// Gets or creates the user's WebSocket client.
    /// </summary>
    IOneTradingSocketClient GetSocketClient(string userIdentifier, HMACCredential? credentials = null, OneTradingEnvironment? environment = null);

    /// <summary>
    /// Removes the user's cached clients when the associated credentials change.
    /// </summary>
    void ClearUserClients(string userIdentifier);
}
