using OneTrading.Net.Objects.Models;
using System.Text.Json.Serialization;

namespace OneTrading.Net.Converters;

/// <summary>
/// Supplies generated JSON metadata for REST requests and responses.
/// </summary>
[JsonSerializable(typeof(OneTradingServerTime))]
[JsonSerializable(typeof(OneTradingCurrency[]))]
[JsonSerializable(typeof(OneTradingInstrument[]))]
[JsonSerializable(typeof(OneTradingOrderBook))]
[JsonSerializable(typeof(OneTradingTicker))]
[JsonSerializable(typeof(OneTradingTicker[]))]
[JsonSerializable(typeof(OneTradingFundingRate[]))]
[JsonSerializable(typeof(OneTradingFundingCalendar[]))]
[JsonSerializable(typeof(CryptoExchange.Net.Objects.Parameters))]
[JsonSerializable(typeof(OneTradingAccount))]
[JsonSerializable(typeof(OneTradingSubAccounts))]
[JsonSerializable(typeof(OneTradingTransferResult))]
[JsonSerializable(typeof(OneTradingFees))]
[JsonSerializable(typeof(OneTradingOrderPage))]
[JsonSerializable(typeof(OneTradingOrderDetails))]
[JsonSerializable(typeof(OneTradingPositions))]
[JsonSerializable(typeof(OneTradingTransactionPage))]
[JsonSerializable(typeof(OneTradingTradePage))]
[JsonSerializable(typeof(OneTradingFundingPaymentPage))]
[JsonSerializable(typeof(OneTradingOrderTrades))]
[JsonSerializable(typeof(OneTradingOrderAcknowledgement))]
internal sealed partial class OneTradingRestSerializerContext : JsonSerializerContext
{ }
