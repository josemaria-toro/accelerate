namespace Zetatech.Accelerate.Telemetry;

/// <summary>
/// A call to a resource that the application depends on.
/// </summary>
public sealed class Dependency : BaseTelemetry
{
    /// <summary>
    /// Gets or sets how long the call took.
    /// </summary>
    public TimeSpan Duration { get; set; }
    /// <summary>
    /// Gets or sets the type of the error, without its message.
    /// </summary>
    public string? ErrorType { get; set; }
    /// <summary>
    /// Gets or sets the kind of dependency, such as <c>http</c>, <c>database</c> or <c>messaging</c>. It is mandatory.
    /// </summary>
    public string Kind { get; set; } = string.Empty;
    /// <summary>
    /// Gets or sets the status or error code.
    /// </summary>
    public string? ResultCode { get; set; }
    /// <summary>
    /// Gets or sets whether the call succeeded.
    /// </summary>
    public bool Succeeded { get; set; }
    /// <summary>
    /// Gets or sets the host, database or queue, without credentials. It is mandatory.
    /// </summary>
    public string Target { get; set; } = string.Empty;
}
