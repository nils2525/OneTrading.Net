using CryptoExchange.Net.Converters.SystemTextJson;
using System.Text.Json.Serialization;

namespace OneTrading.Net.Objects.Models;

/// <summary>
/// Contains a page of funding settlements across the account.
/// </summary>
[SerializationModel]
public sealed record OneTradingFundingPaymentPage
{
    /// <summary>
    /// [<c>account_id</c>] Gets the account identifier.
    /// </summary>
    [JsonPropertyName("account_id")]
    public required string AccountId { get; init; }

    /// <summary>
    /// [<c>funding_payments</c>] Gets funding settlements.
    /// </summary>
    [JsonPropertyName("funding_payments")]
    public required OneTradingFundingPayment[] Payments { get; init; }

    /// <summary>
    /// [<c>from</c>] Gets the inclusive start of the query.
    /// </summary>
    [JsonPropertyName("from")]
    public DateTime? From { get; init; }

    /// <summary>
    /// [<c>to</c>] Gets the exclusive end of the query.
    /// </summary>
    [JsonPropertyName("to")]
    public DateTime? To { get; init; }

    /// <summary>
    /// [<c>limit</c>] Gets the requested number of payments.
    /// </summary>
    [JsonPropertyName("limit")]
    public int? Limit { get; init; }

    /// <summary>
    /// [<c>max_page_size</c>] Gets the requested page size when returned.
    /// </summary>
    [JsonPropertyName("max_page_size")]
    public int? PageSize { get; init; }

    /// <summary>
    /// [<c>cursor</c>] Gets the opaque continuation token, absent or null after the final page.
    /// </summary>
    [JsonPropertyName("cursor")]
    public string? Cursor { get; init; }
}
