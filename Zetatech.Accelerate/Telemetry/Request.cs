namespace Zetatech.Accelerate.Telemetry;

/// <summary>
/// An HTTP request received by the application.
/// </summary>
public sealed class Request : BaseTelemetry
{
    /// <summary>
    /// Gets or sets how long the request took.
    /// </summary>
    public TimeSpan Duration { get; set; }
    /// <summary>
    /// Gets or sets the HTTP method, which is mandatory.
    /// </summary>
    public RequestMethods Method { get; set; }
    /// <summary>
    /// Gets or sets the path, without scheme, domain or query string. It is mandatory.
    /// </summary>
    public string Path { get; set; } = string.Empty;
    /// <summary>
    /// Gets or sets the status of the response.
    /// </summary>
    public int StatusCode { get; set; }
    /// <summary>
    /// Gets or sets whether the request succeeded.
    /// </summary>
    public bool Succeeded { get; set; }
    /// <summary>
    /// Gets or sets the complete URL of the request, including its query string. It is mandatory.
    /// </summary>
    public string Url { get; set; } = string.Empty;
}
