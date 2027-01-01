using CryptoExchange.Net.Converters.SystemTextJson;
using System.Text.Json.Serialization;

namespace OneTrading.Net.Objects.Models;

/// <summary>
/// Identifies the holder and its accounts.
/// </summary>
[SerializationModel]
public sealed record OneTradingSubAccounts
{
    /// <summary>
    /// [<c>account_holder</c>] Gets the main account ID.
    /// </summary>
    [JsonPropertyName("account_holder")]
    public required string AccountHolder { get; init; }

    /// <summary>
    /// [<c>subaccounts</c>] Gets the main account and its children.
    /// </summary>
    [JsonPropertyName("subaccounts")]
    public required OneTradingSubAccount[] Accounts { get; init; }
}
