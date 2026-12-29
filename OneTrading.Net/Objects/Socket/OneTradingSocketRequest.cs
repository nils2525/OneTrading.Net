using System.Text.Json.Serialization;

namespace OneTrading.Net.Objects.Socket;

/// <summary>
/// Sends one channel object to subscribe, or one plain channel name to unsubscribe.
/// </summary>
/// <param name="Type">[<c>type</c>] The requested operation.</param>
/// <param name="Channels">[<c>channels</c>] The channel selection for the operation.</param>
internal sealed record OneTradingSocketRequest<T>(
    [property: JsonPropertyName("type")] string Type,
    [property: JsonPropertyName("channels")] T[] Channels);
