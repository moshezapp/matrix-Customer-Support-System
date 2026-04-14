namespace Backend.Converters;

using System.Text.Json;
using System.Text.Json.Serialization;
using Backend.Enums;

/// <summary>
/// Custom JSON converter for TicketStatus enum that handles case-insensitive parsing
/// and provides clear error messages for invalid values.
/// </summary>
public class TicketStatusConverter : JsonConverter<TicketStatus>
{
    public override TicketStatus Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
    {
        var value = reader.GetString();
        if (Enum.TryParse<TicketStatus>(value, ignoreCase: true, out var status))
            return status;

        throw new JsonException($"Invalid TicketStatus value: '{value}'. Valid values are: {string.Join(", ", Enum.GetNames<TicketStatus>())}");
    }

    public override void Write(Utf8JsonWriter writer, TicketStatus value, JsonSerializerOptions options)
    {
        writer.WriteStringValue(value.ToString());
    }
}
