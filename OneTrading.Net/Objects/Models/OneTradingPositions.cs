using CryptoExchange.Net.Converters.SystemTextJson;
using System.Text.Json.Serialization;

namespace OneTrading.Net.Objects.Models;

/// <summary>
/// Contains the current open futures positions.
/// </summary>
[SerializationModel]
public sealed record OneTradingPositions
{
    /// <summary>
    /// [<c>positions</c>] Gets all positions with open volume.
    /// </summary>
    [JsonPropertyName("positions")]
    public required OneTradingPosition[] Positions { get; init; }
}
