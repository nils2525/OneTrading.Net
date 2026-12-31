using CryptoExchange.Net.Converters.SystemTextJson;
using System.Text.Json.Serialization;

namespace OneTrading.Net.Objects.Models;

/// <summary>
/// Describes the effective fee percentages for one product.
/// </summary>
[SerializationModel]
public sealed record OneTradingFeeTier
{
    /// <summary>
    /// [<c>fee_group_id</c>] Identifies the product group.
    /// </summary>
    [JsonPropertyName("fee_group_id")]
    public required string Product { get; init; }

    /// <summary>
    /// [<c>volume</c>] Gets the volume threshold.
    /// </summary>
    [JsonPropertyName("volume")]
    public required decimal Volume { get; init; }

    /// <summary>
    /// [<c>maker_fee</c>] Gets the maker fee in percentage points.
    /// </summary>
    [JsonPropertyName("maker_fee")]
    public required decimal MakerFee { get; init; }

    /// <summary>
    /// [<c>taker_fee</c>] Gets the taker fee in percentage points.
    /// </summary>
    [JsonPropertyName("taker_fee")]
    public required decimal TakerFee { get; init; }

    /// <summary>
    /// [<c>custom</c>] Indicates a custom fee override when present.
    /// </summary>
    [JsonPropertyName("custom")]
    public bool? Custom { get; init; }
}
