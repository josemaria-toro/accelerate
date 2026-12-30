using System.Net;
using Zetatech.Accelerate.Telemetry;

namespace Zetatech.Accelerate.Tests;

public sealed class TelemetryDataTests
{
    [Fact]
    public void Event_ByDefault_HasEmptyNameAndNoOptionalValues()
    {
        Event data = new();

        Assert.Empty(data.Name);
        Assert.Null(data.ClientAddress);
        Assert.Null(data.Metadata);
        Assert.Null(data.Timestamp);
    }

    [Fact]
    public void Event_KeepsTheCommonValues()
    {
        Dictionary<string, string> metadata = new() { ["region"] = "west" };

        Event data = new()
        {
            ClientAddress = IPAddress.Loopback,
            Metadata = metadata,
            Name = "order-created",
            Timestamp = DateTimeOffset.UnixEpoch
        };

        Assert.Equal(IPAddress.Loopback, data.ClientAddress);
        Assert.Same(metadata, data.Metadata);
        Assert.Equal("order-created", data.Name);
        Assert.Equal(DateTimeOffset.UnixEpoch, data.Timestamp);
    }

    [Fact]
    public void Dependency_KeepsItsValues()
    {
        Dependency data = new()
        {
            Duration = TimeSpan.FromSeconds(2),
            ErrorType = "TimeoutException",
            Kind = "http",
            ResultCode = "504",
            Succeeded = true,
            Target = "example.com"
        };

        Assert.Equal(TimeSpan.FromSeconds(2), data.Duration);
        Assert.Equal("TimeoutException", data.ErrorType);
        Assert.Equal("http", data.Kind);
        Assert.Equal("504", data.ResultCode);
        Assert.True(data.Succeeded);
        Assert.Equal("example.com", data.Target);
    }

    [Fact]
    public void Metric_KeepsItsValues()
    {
        Metric data = new() { Unit = "ms", Value = 1.5 };

        Assert.Equal("ms", data.Unit);
        Assert.Equal(1.5, data.Value);
    }

    [Fact]
    public void PageView_KeepsItsValues()
    {
        PageView data = new()
        {
            AppName = "web",
            AppVersion = "1.2.0",
            Duration = TimeSpan.FromSeconds(1),
            Referrer = "https://example.com/",
            Url = "https://example.com/orders"
        };

        Assert.Equal("web", data.AppName);
        Assert.Equal("1.2.0", data.AppVersion);
        Assert.Equal(TimeSpan.FromSeconds(1), data.Duration);
        Assert.Equal("https://example.com/", data.Referrer);
        Assert.Equal("https://example.com/orders", data.Url);
    }

    [Fact]
    public void Request_ByDefault_HasNoDefinedMethod()
    {
        Request data = new();

        Assert.False(Enum.IsDefined(data.Method));
    }

    [Fact]
    public void Request_KeepsItsValues()
    {
        Request data = new()
        {
            Duration = TimeSpan.FromSeconds(3),
            Method = RequestMethods.Post,
            Path = "/orders",
            StatusCode = 201,
            Succeeded = true,
            Url = "https://example.com/orders"
        };

        Assert.Equal(TimeSpan.FromSeconds(3), data.Duration);
        Assert.Equal(RequestMethods.Post, data.Method);
        Assert.Equal("/orders", data.Path);
        Assert.Equal(201, data.StatusCode);
        Assert.True(data.Succeeded);
        Assert.Equal("https://example.com/orders", data.Url);
    }
}
