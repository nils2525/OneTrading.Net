using CryptoExchange.Net.Converters.SystemTextJson;
using System.Text.Json.Serialization;

namespace OneTrading.Net.Objects.Models;

/// <summary>
/// Lists the funding periods of a market session.
/// </summary>
[SerializationModel]
public sealed record OneTradingFundingSession
{
    /// <summary>
    /// [<c>date</c>] Gets the session date in New York.
    /// </summary>
    [JsonPropertyName("date")]
    public required DateOnly Date { get; init; }

    /// <summary>
    /// [<c>periods</c>] Gets the settlement periods for that session.
    /// </summary>
    [JsonPropertyName("periods")]
    public required OneTradingFundingPeriod[] Periods { get; init; }
}
