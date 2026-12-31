using CryptoExchange.Net.Converters;
using CryptoExchange.Net.Converters.MessageParsing.DynamicConverters;
using CryptoExchange.Net.Converters.SystemTextJson;
using CryptoExchange.Net.Converters.SystemTextJson.MessageHandlers;
using OneTrading.Net.Converters;
using OneTrading.Net.Objects.Models;
using OneTrading.Net.Objects.Socket;
using System.Text.Json;

namespace OneTrading.Net.Clients.MessageHandlers;

/// <summary>
/// Selects messages by their root type and routes explicit subscriptions by instrument.
/// </summary>
internal sealed class OneTradingSocketMessageHandler : JsonSocketMessageHandler
{
    /// <summary>
    /// Gets the same serialization settings for inbound and outgoing frames.
    /// </summary>
    internal static JsonSerializerOptions SerializerSettings { get; } =
        SerializerOptions.WithConverters(JsonSerializerContextCache.GetOrCreate<OneTradingSocketSerializerContext>());

    /// <inheritdoc />
    protected override MessageTypeDefinition[] TypeEvaluators { get; } =
    [
        new()
        {
            // Order events have a deprecated type. Account events still need their specific type.
            Fields = [new PropertyFieldReference("event").WithEqualConstraint("ORDER")],
            StaticIdentifier = "ORDER"
        },
        new()
        {
            Fields = [new PropertyFieldReference("type")],
            TypeIdentifierCallback = static value => value.FieldValue("type")!
        },
        new()
        {
            Fields = [new PropertyFieldReference("error")],
            StaticIdentifier = OneTradingSocketQuery.SubscriptionError
        }
    ];

    /// <inheritdoc />
    public override JsonSerializerOptions Options => SerializerSettings;

    /// <summary>
    /// Registers the instrument selectors for tick histories, executions and book updates.
    /// </summary>
    internal OneTradingSocketMessageHandler()
    {
        AddTopicMapping<OneTradingTradeHistory>(static message => message.Symbol);
        AddTopicMapping<OneTradingTrade>(static message => message.Symbol);
        AddTopicMapping<OneTradingDepth>(static message => message.Symbol);
        AddTopicMapping<OneTradingSocketUpdate<OneTradingBookTicker>>(static message => message.Symbol);
    }
}
