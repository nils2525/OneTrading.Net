using CryptoExchange.Net.Converters.SystemTextJson;
using System.Text.Json.Serialization;

namespace OneTrading.Net.Objects.Models;

/// <summary>
/// Reports the wallet and USD margin totals for the API key's account.
/// </summary>
[SerializationModel]
public sealed record OneTradingAccount
{
    /// <summary>
    /// [<c>account_id</c>] Identifies the account.
    /// </summary>
    [JsonPropertyName("account_id")]
    public required string AccountId { get; init; }

    /// <summary>
    /// [<c>account_equity</c>] Gets the account equity in USD.
    /// </summary>
    [JsonPropertyName("account_equity")]
    public required decimal Equity { get; init; }

    /// <summary>
    /// [<c>margin_available</c>] Gets equity less margin committed in USD.
    /// </summary>
    [JsonPropertyName("margin_available")]
    public required decimal AvailableMargin { get; init; }

    /// <summary>
    /// [<c>margin_used</c>] Gets margin committed to futures positions and orders in USD.
    /// </summary>
    [JsonPropertyName("margin_used")]
    public required decimal UsedMargin { get; init; }

    /// <summary>
    /// [<c>balances</c>] Gets the currency balances.
    /// </summary>
    [JsonPropertyName("balances")]
    public required OneTradingBalance[] Balances { get; init; }
}
