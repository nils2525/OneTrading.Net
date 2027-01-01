using CryptoExchange.Net.Converters.SystemTextJson;
using System.Text.Json.Serialization;

namespace OneTrading.Net.Objects.Models;

/// <summary>
/// Reports a completed subaccount transfer.
/// </summary>
[SerializationModel]
public sealed record OneTradingTransferResult
{
    /// <summary>
    /// [<c>transfer</c>] Gets the outgoing transfer record.
    /// </summary>
    [JsonPropertyName("transfer")]
    public required OneTradingTransfer Transfer { get; init; }
}
