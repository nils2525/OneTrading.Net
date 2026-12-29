using CryptoExchange.Net.Converters.SystemTextJson;
using System.Text.Json.Serialization;

namespace OneTrading.Net.Objects.Models;

/// <summary>
/// Describes the base or quote asset of a market.
/// </summary>
[SerializationModel]
public sealed record OneTradingInstrumentAsset
{
    /// <summary>
    /// [<c>code</c>] Gets the currency or underlying code.
    /// </summary>
    [JsonPropertyName("code")]
    public required string Code { get; init; }

    /// <summary>
    /// [<c>precision</c>] Gets the asset precision in decimal places.
    /// </summary>
    [JsonPropertyName("precision")]
    public required int Precision { get; init; }
}
