using OneTrading.Net.Objects.Models;
using OneTrading.Net.Objects.Socket;
using System.Text.Json.Serialization;

namespace OneTrading.Net.Converters;

/// <summary>
/// Supplies serialization metadata for the native WebSocket requests and replies.
/// </summary>
[JsonSerializable(typeof(object))]
[JsonSerializable(typeof(OneTradingSocketRequest<OneTradingSocketChannel>))]
[JsonSerializable(typeof(OneTradingSocketRequest<string>))]
[JsonSerializable(typeof(OneTradingSocketResponse))]
[JsonSerializable(typeof(OneTradingSocketUpdate<OneTradingBookTicker>))]
[JsonSerializable(typeof(OneTradingSocketUpdate<OneTradingMarkPrice>))]
[JsonSerializable(typeof(OneTradingTradeHistory))]
internal sealed partial class OneTradingSocketSerializerContext : JsonSerializerContext
{ }
