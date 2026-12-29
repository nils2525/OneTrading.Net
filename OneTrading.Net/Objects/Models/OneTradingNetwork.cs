using CryptoExchange.Net.Converters.SystemTextJson;
using System.Text.Json.Serialization;

namespace OneTrading.Net.Objects.Models;

/// <summary>
/// Identifies one supported deposit network and its token.
/// </summary>
[SerializationModel]
public sealed record OneTradingNetwork
{
    /// <summary>
    /// [<c>network</c>] Gets the stable network identifier.
    /// </summary>
    [JsonPropertyName("network")]
    public required string Network { get; init; }

    /// <summary>
    /// [<c>name</c>] Gets the network display name.
    /// </summary>
    [JsonPropertyName("name")]
    public required string Name { get; init; }

    /// <summary>
    /// [<c>is_default</c>] Indicates whether this is the default deposit network.
    /// </summary>
    [JsonPropertyName("is_default")]
    public required bool IsDefault { get; init; }

    /// <summary>
    /// [<c>token_standard</c>] Gets the token standard, or null for a native coin.
    /// </summary>
    [JsonPropertyName("token_standard")]
    public string? TokenStandard { get; init; }

    /// <summary>
    /// [<c>contract_address</c>] Gets the contract address or mint, or null for a native coin.
    /// </summary>
    [JsonPropertyName("contract_address")]
    public string? ContractAddress { get; init; }

    /// <summary>
    /// [<c>destination_tag_type</c>] Gets the required tag or memo type, if any.
    /// </summary>
    [JsonPropertyName("destination_tag_type")]
    public string? DestinationTagType { get; init; }
}
