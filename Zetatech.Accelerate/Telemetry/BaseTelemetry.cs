using System.Net;

namespace Zetatech.Accelerate.Telemetry;

/// <summary>
/// The base class of telemetry data.
/// </summary>
public abstract class BaseTelemetry
{
    /// <summary>
    /// Gets or sets the address of the client.
    /// Telemetry stores only the address given here.
    /// </summary>
    public IPAddress? ClientAddress { get; set; }
    /// <summary>
    /// Gets or sets additional values of the data.
    /// Do not add secrets or personal data.
    /// </summary>
    public IDictionary<string, string>? Metadata { get; set; }
    /// <summary>
    /// Gets or sets the name, which is mandatory.
    /// </summary>
    public string Name { get; set; } = string.Empty;
    /// <summary>
    /// Gets or sets when it happened.
    /// The current time is used when it is not given, minus the duration of requests and dependencies.
    /// </summary>
    public DateTimeOffset? Timestamp { get; set; }
}
