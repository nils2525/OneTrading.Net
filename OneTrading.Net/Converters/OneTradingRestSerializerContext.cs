using OneTrading.Net.Objects.Models;
using System.Text.Json.Serialization;

namespace OneTrading.Net.Converters;

/// <summary>
/// Supplies generated JSON metadata for the public REST responses.
/// </summary>
[JsonSerializable(typeof(OneTradingServerTime))]
[JsonSerializable(typeof(OneTradingCurrency[]))]
[JsonSerializable(typeof(OneTradingInstrument[]))]
[JsonSerializable(typeof(OneTradingOrderBook))]
[JsonSerializable(typeof(OneTradingTicker))]
[JsonSerializable(typeof(OneTradingTicker[]))]
internal sealed partial class OneTradingRestSerializerContext : JsonSerializerContext
{ }
