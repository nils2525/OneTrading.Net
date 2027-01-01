using CryptoExchange.Net.Converters.SystemTextJson;
using System.Text.Json.Serialization;

namespace OneTrading.Net.Objects.Models;

/// <summary>
/// Describes an account in the authenticated holder’s portfolio.
/// </summary>
[SerializationModel]
public sealed record OneTradingSubAccount
{
    /// <summary>
    /// [<c>account_id</c>] Identifies the account.
    /// </summary>
    [JsonPropertyName("account_id")]
    public required string AccountId { get; init; }

    /// <summary>
    /// [<c>state</c>] Gets the account status.
    /// </summary>
    [JsonPropertyName("state")]
    public required string State { get; init; }

    /// <summary>
    /// [<c>name</c>] Gets the account name.
    /// </summary>
    [JsonPropertyName("name")]
    public required string Name { get; init; }

    /// <summary>
    /// [<c>created</c>] Gets the creation time.
    /// </summary>
    [JsonPropertyName("created")]
    public required DateTime Created { get; init; }
}
