using CryptoExchange.Net.Converters.SystemTextJson;
using System.Text.Json.Serialization;

namespace OneTrading.Net.Objects.Models;

/// <summary>
/// Describes the next settlement and any upcoming calendar sessions for an instrument.
/// </summary>
[SerializationModel]
public sealed record OneTradingFundingCalendar
{
    /// <summary>
    /// [<c>instrument_code</c>] Gets the instrument code.
    /// </summary>
    [JsonPropertyName("instrument_code")]
    public required string Symbol { get; init; }

    /// <summary>
    /// [<c>funding_schedule</c>] Gets the funding rule when the instrument has one.
    /// </summary>
    [JsonPropertyName("funding_schedule")]
    public OneTradingFundingSchedule? Schedule { get; init; }

    /// <summary>
    /// [<c>next_funding_time</c>] Gets the next settlement time in UTC when available.
    /// </summary>
    [JsonPropertyName("next_funding_time")]
    public DateTime? NextFundingTime { get; init; }

    /// <summary>
    /// [<c>sessions</c>] Gets the session calendar for session-based schedules.
    /// </summary>
    [JsonPropertyName("sessions")]
    public OneTradingFundingSession[]? Sessions { get; init; }
}
