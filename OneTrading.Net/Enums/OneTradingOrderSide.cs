using System.Text.Json.Serialization;
using CryptoExchange.Net.Attributes;
using CryptoExchange.Net.Converters.SystemTextJson;

namespace OneTrading.Net.Enums;

/// <summary>
/// Identifies the direction of an order on One Trading.
/// </summary>
[JsonConverter(typeof(EnumConverter<OneTradingOrderSide>))]
public enum OneTradingOrderSide
{
    /// <summary>
    /// [<c>BUY</c>] The order buys the base asset.
    /// </summary>
    [Map("BUY")]
    Buy,

    /// <summary>
    /// [<c>SELL</c>] The order sells the base asset.
    /// </summary>
    [Map("SELL")]
    Sell
}
