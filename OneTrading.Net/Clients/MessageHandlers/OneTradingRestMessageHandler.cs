using CryptoExchange.Net.Converters.SystemTextJson;
using CryptoExchange.Net.Converters.SystemTextJson.MessageHandlers;
using CryptoExchange.Net.Objects;
using CryptoExchange.Net.Objects.Errors;
using OneTrading.Net.Converters;
using System.Net.Http.Headers;
using System.Text.Json;

namespace OneTrading.Net.Clients.MessageHandlers;

/// <summary>
/// Preserves One Trading error codes and the optional message on failed HTTP requests.
/// </summary>
internal sealed class OneTradingRestMessageHandler : JsonRestMessageHandler
{
    /// <inheritdoc />
    public override JsonSerializerOptions Options { get; } = SerializerOptions.WithConverters(OneTradingRestSerializerContext.Default);

    /// <inheritdoc />
    public override async ValueTask<Error> ParseErrorResponse(int httpStatusCode, HttpResponseHeaders responseHeaders, Stream responseStream)
    {
        var (error, document) = await GetJsonDocument(responseStream).ConfigureAwait(false);
        if (error != null)
            return error;

        using (document)
        {
            var root = document!.RootElement;
            if (root.ValueKind != JsonValueKind.Object || !root.TryGetProperty("error", out var value) || value.ValueKind != JsonValueKind.String)
                return new ServerError(httpStatusCode, ErrorInfo.Unknown);

            // Older endpoints return the whole message in the error field.
            var code = value.GetString()!;
            var message = root.TryGetProperty("error_message", out var detail) ? detail.GetString() : null;
            return new ServerError(code, OneTradingErrors.RestErrors.GetErrorInfo(code, message ?? code));
        }
    }
}
