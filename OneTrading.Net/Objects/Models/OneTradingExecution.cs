using CryptoExchange.Net.Converters.SystemTextJson;
using System.Text.Json.Serialization;

namespace OneTrading.Net.Objects.Models;

/// <summary>
/// Associates a private execution with its fee.
/// </summary>
[SerializationModel]
public sealed record OneTradingExecution
{
    /// <summary>
    /// [<c>trade</c>] Gets the execution.
    /// </summary>
    [JsonPropertyName("trade")]
    public required OneTradingFill Trade { get; init; }

    /// <summary>
    /// [<c>fee</c>] Gets the associated fee when reported.
    /// </summary>
    [JsonPropertyName("fee")]
    public OneTradingFee? Fee { get; init; }
}
