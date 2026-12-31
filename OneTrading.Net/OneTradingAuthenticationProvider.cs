using CryptoExchange.Net.Authentication;
using CryptoExchange.Net.Clients;
using CryptoExchange.Net.Converters.SystemTextJson;
using CryptoExchange.Net.Objects;
using CryptoExchange.Net.Sockets;
using CryptoExchange.Net.Sockets.Default;
using OneTrading.Net.Converters;
using OneTrading.Net.Objects.Socket;

namespace OneTrading.Net;

/// <summary>
/// Signs private requests and fresh socket logins according to the
/// <see href="https://docs.onetrading.com/docs/exchange/rest/api-keys">API key protocol</see>.
/// </summary>
internal sealed class OneTradingAuthenticationProvider(HMACCredential credentials)
    : AuthenticationProvider<HMACCredential, HMACCredential>(credentials, credentials)
{
    private static readonly SystemTextJsonMessageSerializer Serializer = new(SerializerOptions.WithConverters(OneTradingRestSerializerContext.Default));

    /// <inheritdoc />
    public override void ProcessRequest(RestApiClient apiClient, RestRequestConfiguration requestConfig)
    {
        var definition = requestConfig.RequestDefinition;
        if (!definition.Authenticated)
            return;

        var query = requestConfig.GetQueryString();
        requestConfig.SetQueryString(query);
        var body = string.Empty;
        if (requestConfig.ParameterPosition == HttpMethodParameterPosition.InBody)
        {
            body = GetSerializedBody(Serializer, requestConfig.BodyParameters);
            requestConfig.SetBodyContent(body);
        }

        // The API prefix /fast belongs to the base address and is excluded from the signature.
        var timestamp = GetMillisecondTimestamp(apiClient, includeOneSecondOffset: false);
        var hash = SignSHA256(body).ToLowerInvariant();
        var signature = SignHMACSHA256($"{Key}\n{timestamp}\n{definition.Method.Method}\n{definition.Path}\n{query}\n{hash}");
        requestConfig.Headers ??= new Dictionary<string, string>();
        requestConfig.Headers["X-1T-Key"] = Key;
        requestConfig.Headers["X-1T-Timestamp"] = timestamp;
        requestConfig.Headers["X-1T-Content-SHA256"] = hash;
        requestConfig.Headers["X-1T-Signature"] = signature.ToLowerInvariant();
    }

    /// <inheritdoc />
    public override Query GetAuthenticationQuery(SocketApiClient apiClient, SocketConnection connection, Dictionary<string, object?>? context = null)
    {
        var timestamp = GetMillisecondTimestamp(apiClient, includeOneSecondOffset: false);
        var signature = SignHMACSHA256($"{Key}\n{timestamp}\n1t-ws-login").ToLowerInvariant();
        return new OneTradingLoginQuery($"{Key}.{timestamp}.{signature}");
    }
}
