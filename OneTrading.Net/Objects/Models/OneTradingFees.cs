using CryptoExchange.Net.Converters.SystemTextJson;
using System.Text.Json.Serialization;

namespace OneTrading.Net.Objects.Models;

/// <summary>
/// Reports product fee tiers based on volume across the holder's accounts.
/// </summary>
[SerializationModel]
public sealed record OneTradingFees
{
    /// <summary>
    /// [<c>account_id</c>] Identifies the account.
    /// </summary>
    [JsonPropertyName("account_id")]
    public required string AccountId { get; init; }

    /// <summary>
    /// [<c>running_volumes</c>] Gets trading volumes by product.
    /// </summary>
    [JsonPropertyName("running_volumes")]
    public required OneTradingVolume[] Volumes { get; init; }

    /// <summary>
    /// [<c>active_fee_tiers</c>] Gets effective rates by product.
    /// </summary>
    [JsonPropertyName("active_fee_tiers")]
    public required OneTradingFeeTier[] Tiers { get; init; }
}
