using CryptoExchange.Net.Converters.SystemTextJson;
using System.Text.Json.Serialization;

namespace OneTrading.Net.Objects.Models;

/// <summary>
/// Identifies a completed internal transfer.
/// </summary>
[SerializationModel]
public sealed record OneTradingTransfer
{
    /// <summary>
    /// [<c>account_holder</c>] Gets the debited account ID.
    /// </summary>
    [JsonPropertyName("account_holder")]
    public required string AccountHolder { get; init; }

    /// <summary>
    /// [<c>transfer_id</c>] Gets the exchange transfer ID.
    /// </summary>
    [JsonPropertyName("transfer_id")]
    public required string TransferId { get; init; }

    /// <summary>
    /// [<c>source_account_id</c>] Gets the source account ID.
    /// </summary>
    [JsonPropertyName("source_account_id")]
    public required string SourceAccountId { get; init; }

    /// <summary>
    /// [<c>destination_account_id</c>] Gets the recipient account ID.
    /// </summary>
    [JsonPropertyName("destination_account_id")]
    public required string DestinationAccountId { get; init; }

    /// <summary>
    /// [<c>currency</c>] Gets the transferred currency.
    /// </summary>
    [JsonPropertyName("currency")]
    public required string Currency { get; init; }

    /// <summary>
    /// [<c>amount</c>] Gets the credited amount.
    /// </summary>
    [JsonPropertyName("amount")]
    public required decimal Amount { get; init; }

    /// <summary>
    /// [<c>time</c>] Gets the transfer time.
    /// </summary>
    [JsonPropertyName("time")]
    public required DateTime Time { get; init; }
}
