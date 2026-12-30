using System.Diagnostics.CodeAnalysis;

namespace Zetatech.Accelerate.Telemetry;

/// <summary>
/// Something that happened in the application.
/// </summary>
[SuppressMessage("Naming", "CA1716:Identifiers should not match keywords", Justification = "Event is the clearest name and the framework targets C#.")]
public sealed class Event : BaseTelemetry
{
}
