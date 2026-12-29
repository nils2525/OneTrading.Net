# OneTrading.Net

A .NET 10 client for [One Trading](https://docs.onetrading.com/) public spot and futures market data, built on [CryptoExchange.Net](https://github.com/JKorf/CryptoExchange.Net). All operations work without an API key.

Build the library with `dotnet build OneTrading.Net/OneTrading.Net.csproj`. Reference that project in your application to run this example.

```csharp
using OneTrading.Net.Clients;

using var rest = new OneTradingRestClient();
var instruments = await rest.ExchangeApi.GetInstrumentsAsync();
if (!instruments.Success)
    throw new InvalidOperationException(instruments.Error.ToString());

foreach (var market in instruments.Data.Where(m => m.State == "ACTIVE"))
    Console.WriteLine($"{market.Symbol} {market.Type}");

using var socket = new OneTradingSocketClient();
var books = await socket.ExchangeApi.SubscribeToBookTickerUpdatesAsync(
    ["BTC_USDC", "BTC_USD_P"],
    update => Console.WriteLine($"{update.Symbol} {update.Data.BestBidPrice} / {update.Data.BestAskPrice}"));
if (!books.Success)
    throw new InvalidOperationException(books.Error.ToString());

await Task.Delay(TimeSpan.FromSeconds(10));
await books.Data.CloseAsync();
```

[REST](https://docs.onetrading.com/docs/exchange/rest) provides server time, currencies and deposit networks, instruments, best quotes, and rolling 24-hour tickers. Use `GetTickersAsync` for a market-wide snapshot. Volume on the venue is reported separately from global volume.

[WebSocket](https://docs.onetrading.com/docs/exchange/websocket) supports these subscriptions.

- `SubscribeToTradeUpdatesAsync` delivers each market's opening history in chronological order. Each later update contains a single trade. Use the individual trade timestamp for execution time.
- `SubscribeToBookTickerUpdatesAsync` sends the current best prices and quantities and replaces both sides on each change.
- `SubscribeToMarkPriceUpdatesAsync` covers all futures and includes the index price when available.

Batch instrument codes in one call when they share a lifetime. [Unsubscribing](https://docs.onetrading.com/docs/exchange/websocket/connection/unsubscribe) removes a whole channel, so each independent batch uses a separate connection.
