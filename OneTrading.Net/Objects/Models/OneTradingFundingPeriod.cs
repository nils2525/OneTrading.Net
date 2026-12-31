using CryptoExchange.Net.Converters.SystemTextJson;
using System.Text.Json.Serialization;

namespace OneTrading.Net.Objects.Models;

/// <summary>
/// Defines a funding period within a market session.
/// </summary>
[SerializationModel]
public sealed record OneTradingFundingPeriod
{
    /// <summary>
    /// [<c>period_number</c>] Gets the period number within the session.
    /// </summary>
    [JsonPropertyName("period_number")]
    public required int PeriodNumber { get; init; }

    /// <summary>
    /// [<c>start</c>] Gets the UTC period start.
    /// </summary>
    [JsonPropertyName("start")]
    public required DateTime Start { get; init; }

    /// <summary>
    /// [<c>end</c>] Gets the UTC settlement time.
    /// </summary>
    [JsonPropertyName("end")]
    public required DateTime End { get; init; }

    /// <summary>
    /// [<c>duration_minutes</c>] Gets the length of this period in minutes.
    /// </summary>
    [JsonPropertyName("duration_minutes")]
    public required int DurationMinutes { get; init; }
}
