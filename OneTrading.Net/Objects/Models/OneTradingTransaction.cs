using CryptoExchange.Net.Converters.SystemTextJson;
using System.Text.Json.Serialization;

namespace OneTrading.Net.Objects.Models;

/// <summary>
/// Describes a wallet movement for the selected account.
/// </summary>
[SerializationModel]
public sealed record OneTradingTransaction
{
    /// <summary>
    /// [<c>transaction_id</c>] Gets the native transaction identifier.
    /// </summary>
    [JsonPropertyName("transaction_id")]
    public required string TransactionId { get; init; }

    /// <summary>
    /// [<c>account_id</c>] Gets the account identifier.
    /// </summary>
    [JsonPropertyName("account_id")]
    public required string AccountId { get; init; }

    /// <summary>
    /// [<c>type</c>] Gets the native transfer method or charge type.
    /// </summary>
    [JsonPropertyName("type")]
    public required string Type { get; init; }

    /// <summary>
    /// [<c>direction</c>] Gets the direction relative to this account.
    /// </summary>
    [JsonPropertyName("direction")]
    public required string Direction { get; init; }

    /// <summary>
    /// [<c>status</c>] Gets the current processing state.
    /// </summary>
    [JsonPropertyName("status")]
    public required string Status { get; init; }

    /// <summary>
    /// [<c>currency</c>] Gets the currency of all amounts.
    /// </summary>
    [JsonPropertyName("currency")]
    public required string Asset { get; init; }

    /// <summary>
    /// [<c>amount</c>] Gets the gross amount before fees.
    /// </summary>
    [JsonPropertyName("amount")]
    public required decimal Amount { get; init; }

    /// <summary>
    /// [<c>fee_amount</c>] Gets the fee deducted from the gross amount.
    /// </summary>
    [JsonPropertyName("fee_amount")]
    public required decimal FeeAmount { get; init; }

    /// <summary>
    /// [<c>net_amount</c>] Gets the amount delivered after fees.
    /// </summary>
    [JsonPropertyName("net_amount")]
    public required decimal NetAmount { get; init; }

    /// <summary>
    /// [<c>requested_at</c>] Gets the time used for history filters.
    /// </summary>
    [JsonPropertyName("requested_at")]
    public required DateTime RequestedAt { get; init; }

    /// <summary>
    /// [<c>confirmed_at</c>] Gets the confirmation time.
    /// </summary>
    [JsonPropertyName("confirmed_at")]
    public DateTime? ConfirmedAt { get; init; }

    /// <summary>
    /// [<c>completed_at</c>] Gets the completion time.
    /// </summary>
    [JsonPropertyName("completed_at")]
    public DateTime? CompletedAt { get; init; }

    /// <summary>
    /// [<c>source_account</c>] Gets the originating account.
    /// </summary>
    [JsonPropertyName("source_account")]
    public string? SourceAccount { get; init; }

    /// <summary>
    /// [<c>destination_account</c>] Gets the receiving account.
    /// </summary>
    [JsonPropertyName("destination_account")]
    public string? DestinationAccount { get; init; }

    /// <summary>
    /// [<c>payout_account_label</c>] Gets the payout account label.
    /// </summary>
    [JsonPropertyName("payout_account_label")]
    public string? PayoutAccountLabel { get; init; }

    /// <summary>
    /// [<c>iban</c>] Gets the international bank account number.
    /// </summary>
    [JsonPropertyName("iban")]
    public string? Iban { get; init; }

    /// <summary>
    /// [<c>bic</c>] Gets the bank identifier code.
    /// </summary>
    [JsonPropertyName("bic")]
    public string? Bic { get; init; }

    /// <summary>
    /// [<c>blockchain_transaction_id</c>] Gets the on-chain transaction identifier.
    /// </summary>
    [JsonPropertyName("blockchain_transaction_id")]
    public string? BlockchainTransactionId { get; init; }
}
