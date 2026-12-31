using CryptoExchange.Net.Converters.SystemTextJson;
using System.Text.Json.Serialization;

namespace OneTrading.Net.Objects.Models;

/// <summary>
/// Describes volume used to determine a product's fee tier.
/// </summary>
[SerializationModel]
public sealed record OneTradingVolume
{
    /// <summary>
    /// [<c>fee_group_id</c>] Identifies the product group.
    /// </summary>
    [JsonPropertyName("fee_group_id")]
    public required string Product { get; init; }

    /// <summary>
    /// [<c>volume</c>] Gets the rolling traded volume.
    /// </summary>
    [JsonPropertyName("volume")]
    public required decimal Volume { get; init; }

    /// <summary>
    /// [<c>currency</c>] Gets the currency in which volume is measured.
    /// </summary>
    [JsonPropertyName("currency")]
    public required string Asset { get; init; }
}
