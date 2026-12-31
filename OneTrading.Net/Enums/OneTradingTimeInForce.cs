using CryptoExchange.Net.Attributes;
using CryptoExchange.Net.Converters.SystemTextJson;
using System.Text.Json.Serialization;

namespace OneTrading.Net.Enums;

/// <summary>
/// Specifies the matching instruction for a limit order.
/// </summary>
[JsonConverter(typeof(EnumConverter<OneTradingTimeInForce>))]
public enum OneTradingTimeInForce
{
    /// <summary>
    /// [<c>GOOD_TILL_CANCELLED</c>] Keeps the order open until filled or cancelled.
    /// </summary>
    [Map("GOOD_TILL_CANCELLED")]
    GoodTillCancelled,

    /// <summary>
    /// [<c>IMMEDIATE_OR_CANCELLED</c>] Cancels the unmatched remainder immediately.
    /// </summary>
    [Map("IMMEDIATE_OR_CANCELLED")]
    ImmediateOrCancelled,

    /// <summary>
    /// [<c>FILL_OR_KILL</c>] Requires immediate execution in full.
    /// </summary>
    [Map("FILL_OR_KILL")]
    FillOrKill,

    /// <summary>
    /// [<c>POST_ONLY</c>] Prevents taking liquidity.
    /// </summary>
    [Map("POST_ONLY")]
    PostOnly
}
