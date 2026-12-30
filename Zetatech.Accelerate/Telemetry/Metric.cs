namespace Zetatech.Accelerate.Telemetry;

/// <summary>
/// A measurement.
/// </summary>
public sealed class Metric : BaseTelemetry
{
    /// <summary>
    /// Gets or sets the unit of the value.
    /// </summary>
    public string? Unit { get; set; }
    /// <summary>
    /// Gets or sets the measured value, a finite number.
    /// </summary>
    public double Value { get; set; }
}
