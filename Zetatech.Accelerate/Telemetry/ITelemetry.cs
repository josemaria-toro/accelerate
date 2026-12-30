namespace Zetatech.Accelerate.Telemetry;

/// <summary>
/// Records telemetry without waiting for it to be stored.
/// URLs are stored complete, including their path and query string, but without credentials.
/// </summary>
/// <remarks>
/// When no timestamp is given, the current time is used, minus the duration of requests and dependencies.
/// Only the client address given in the data is stored.
/// Each implementation defines and documents the outcome of invalid data and of failures while storing it.
/// </remarks>
public interface ITelemetry
{
    /// <summary>
    /// Records a dependency.
    /// </summary>
    /// <param name="dependencyData">
    /// The data.
    /// </param>
    /// <param name="cancellationToken">
    /// The token to cancel the operation.
    /// If it is already canceled, nothing is recorded.
    /// </param>
    /// <returns>
    /// A task that completes when the data has been accepted.
    /// </returns>
    Task TrackAsync(Dependency dependencyData, CancellationToken cancellationToken = default);
    /// <summary>
    /// Records an event.
    /// </summary>
    /// <param name="eventData">
    /// The data.
    /// </param>
    /// <param name="cancellationToken">
    /// The token to cancel the operation.
    /// If it is already canceled, nothing is recorded.
    /// </param>
    /// <returns>
    /// A task that completes when the data has been accepted.
    /// </returns>
    Task TrackAsync(Event eventData, CancellationToken cancellationToken = default);
    /// <summary>
    /// Records a metric.
    /// </summary>
    /// <param name="metricData">
    /// The data.
    /// </param>
    /// <param name="cancellationToken">
    /// The token to cancel the operation.
    /// If it is already canceled, nothing is recorded.
    /// </param>
    /// <returns>
    /// A task that completes when the data has been accepted.
    /// </returns>
    Task TrackAsync(Metric metricData, CancellationToken cancellationToken = default);
    /// <summary>
    /// Records a page view.
    /// </summary>
    /// <param name="pageViewData">
    /// The data.
    /// </param>
    /// <param name="cancellationToken">
    /// The token to cancel the operation.
    /// If it is already canceled, nothing is recorded.
    /// </param>
    /// <returns>
    /// A task that completes when the data has been accepted.
    /// </returns>
    Task TrackAsync(PageView pageViewData, CancellationToken cancellationToken = default);
    /// <summary>
    /// Records a request.
    /// </summary>
    /// <param name="requestData">
    /// The data.
    /// </param>
    /// <param name="cancellationToken">
    /// The token to cancel the operation.
    /// If it is already canceled, nothing is recorded.
    /// </param>
    /// <returns>
    /// A task that completes when the data has been accepted.
    /// </returns>
    Task TrackAsync(Request requestData, CancellationToken cancellationToken = default);
}
