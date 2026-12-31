using CryptoExchange.Net.Converters.SystemTextJson;
using System.Text.Json.Serialization;

namespace OneTrading.Net.Objects.Models;

/// <summary>
/// Contains account executions for an interval or a single futures position.
/// </summary>
[SerializationModel]
public sealed record OneTradingTradePage
{
    /// <summary>
    /// [<c>trade_history</c>] Gets executions with their fees.
    /// </summary>
    [JsonPropertyName("trade_history")]
    public required OneTradingExecution[] Trades { get; init; }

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
