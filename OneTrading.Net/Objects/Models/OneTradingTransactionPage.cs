using CryptoExchange.Net.Converters.SystemTextJson;
using System.Text.Json.Serialization;

namespace OneTrading.Net.Objects.Models;

/// <summary>
/// Contains one page of deposits, withdrawals and other account movements.
/// </summary>
[SerializationModel]
public sealed record OneTradingTransactionPage
{
    /// <summary>
    /// [<c>transactions</c>] Gets the account movements in request time order.
    /// </summary>
    [JsonPropertyName("transactions")]
    public required OneTradingTransaction[] Transactions { get; init; }

    /// <summary>
    /// [<c>cursor</c>] Gets the opaque continuation token, absent or null after the final page.
    /// </summary>
    [JsonPropertyName("cursor")]
    public string? Cursor { get; init; }
}
