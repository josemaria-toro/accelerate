using System.Text.Json;
using Zetatech.Accelerate.Messaging;

namespace Zetatech.Accelerate.Tests;

public sealed class MessageTests
{
    [Fact]
    public void Message_KeepsItsValues()
    {
        object content = new();
        Guid id = Guid.CreateVersion7();

        Message<object> message = new()
        {
            Content = content,
            Id = id,
            PublishedAt = DateTimeOffset.UnixEpoch,
            SpanId = "00f067aa0ba902b7",
            TraceId = "4bf92f3577b34da6a3ce929d0e0e4736"
        };

        Assert.Same(content, message.Content);
        Assert.Equal(id, message.Id);
        Assert.Equal(DateTimeOffset.UnixEpoch, message.PublishedAt);
        Assert.Equal("00f067aa0ba902b7", message.SpanId);
        Assert.Equal("4bf92f3577b34da6a3ce929d0e0e4736", message.TraceId);
    }

    [Fact]
    public void Message_WithoutTrace_HasEmptyTraceValues()
    {
        Message<object> message = new()
        {
            Content = new object(),
            Id = Guid.CreateVersion7(),
            PublishedAt = DateTimeOffset.UnixEpoch
        };

        Assert.Empty(message.SpanId);
        Assert.Empty(message.TraceId);
    }

    [Fact]
    public void Schema_DeclaresTheMessagePropertiesAndTheContentContract()
    {
        using Stream? stream = typeof(Message<>).Assembly
            .GetManifestResourceStream("Zetatech.Accelerate.Messaging.message.v1.schema.json");

        Assert.NotNull(stream);

        using JsonDocument schema = JsonDocument.Parse(stream);

        string[] expected = [.. typeof(Message<>)
            .GetProperties()
            .Select(property => JsonNamingPolicy.CamelCase.ConvertName(property.Name))
            .Append("schemaVersion")
            .Append("type")
            .Order(StringComparer.Ordinal)];
        string[] properties = [.. schema.RootElement
            .GetProperty("properties")
            .EnumerateObject()
            .Select(property => property.Name)
            .Order(StringComparer.Ordinal)];
        string[] required = [.. schema.RootElement
            .GetProperty("required")
            .EnumerateArray()
            .Select(name => name.GetString()!)
            .Order(StringComparer.Ordinal)];

        Assert.Equal(expected, properties);
        Assert.Equal(expected, required);
    }
}
