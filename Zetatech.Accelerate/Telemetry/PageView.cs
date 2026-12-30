namespace Zetatech.Accelerate.Telemetry;

/// <summary>
/// A page seen by a user.
/// </summary>
public sealed class PageView : BaseTelemetry
{
    /// <summary>
    /// Gets or sets the name of the front end, when it is not the application that records it.
    /// </summary>
    public string? AppName { get; set; }
    /// <summary>
    /// Gets or sets the version of the front end.
    /// </summary>
    public string? AppVersion { get; set; }
    /// <summary>
    /// Gets or sets how long the page took to load.
    /// </summary>
    public TimeSpan? Duration { get; set; }
    /// <summary>
    /// Gets or sets the complete previous URL, including its query string.
    /// </summary>
    public string? Referrer { get; set; }
    /// <summary>
    /// Gets or sets the complete URL of the page, including its query string. It is mandatory.
    /// </summary>
    public string Url { get; set; } = string.Empty;
}
