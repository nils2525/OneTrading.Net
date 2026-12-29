using CryptoExchange.Net.Converters.SystemTextJson;
using System.Text.Json.Serialization;

namespace OneTrading.Net.Objects.Models;

/// <summary>
/// Describes the fixed interval or trading session used for funding.
/// </summary>
[SerializationModel]
public sealed record OneTradingFundingSchedule
{
    /// <summary>
    /// [<c>type</c>] Gets the funding schedule type.
    /// </summary>
    [JsonPropertyName("type")]
    public required string Type { get; init; }

    /// <summary>
    /// [<c>period_minutes</c>] Gets the fixed funding period in minutes.
    /// </summary>
    [JsonPropertyName("period_minutes")]
    public int? PeriodMinutes { get; init; }

    /// <summary>
    /// [<c>calendar</c>] Gets the calendar for a session-based schedule.
    /// </summary>
    [JsonPropertyName("calendar")]
    public string? Calendar { get; init; }

    /// <summary>
    /// [<c>max_periods_per_day</c>] Gets the number of funding periods in a full session.
    /// </summary>
    [JsonPropertyName("max_periods_per_day")]
    public int? MaxPeriodsPerDay { get; init; }

    /// <summary>
    /// [<c>split</c>] Gets the rule for dividing a trading session into periods.
    /// </summary>
    [JsonPropertyName("split")]
    public string? Split { get; init; }
}
