using System.Text.Json.Serialization;

namespace OneTrading.Net.Objects.Socket;

/// <summary>
/// Describes the requested channel and any explicit instrument selection.
/// </summary>
/// <param name="Name">[<c>name</c>] The native channel identifier.</param>
/// <param name="Symbols">[<c>instrument_codes</c>] Native instruments. Omit for all mark prices.</param>
internal sealed record OneTradingSocketChannel(
    [property: JsonPropertyName("name")] string Name,
    [property: JsonPropertyName("instrument_codes"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] string[]? Symbols);
