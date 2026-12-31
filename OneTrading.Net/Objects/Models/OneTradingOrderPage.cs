using CryptoExchange.Net.Converters.SystemTextJson;
using System.Text.Json.Serialization;

namespace OneTrading.Net.Objects.Models;

/// <summary>
/// Contains a page of account orders and an opaque continuation cursor.
/// </summary>
[SerializationModel]
public sealed record OneTradingOrderPage
{
    /// <summary>
    /// [<c>order_history</c>] Gets the order entries.
    /// </summary>
    [JsonPropertyName("order_history")]
    public required OneTradingOrderDetails[] Orders { get; init; }

    /// <summary>
    /// [<c>max_page_size</c>] Gets the requested page size.
    /// </summary>
    [JsonPropertyName("max_page_size")]
    public required int PageSize { get; init; }

    /// <summary>
    /// [<c>cursor</c>] Gets the continuation token, absent on the last page.
    /// </summary>
    [JsonPropertyName("cursor")]
    public string? Cursor { get; init; }

    /// <summary>
    /// [<c>from</c>] Gets the start of the queried period.
    /// </summary>
    [JsonPropertyName("from")]
    public DateTime? From { get; init; }

    /// <summary>
    /// [<c>to</c>] Gets the inclusive end of the queried period.
    /// </summary>
    [JsonPropertyName("to")]
    public DateTime? To { get; init; }
}
