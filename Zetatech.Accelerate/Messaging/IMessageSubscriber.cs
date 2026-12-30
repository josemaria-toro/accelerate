namespace Zetatech.Accelerate.Messaging;

/// <summary>
/// Receives and processes the messages of one queue.
/// </summary>
/// <remarks>
/// <para>
/// Each implementation is specific to one queue, which it documents together with the type of its content.
/// Receiving and processing are part of the implementation.
/// </para>
/// <para>
/// Each message is delivered at least once and keeps its identifier, so processing must tolerate duplicates.
/// A message is removed from the queue only after its processing completes.
/// A message is validated against its contracts before it is processed. An invalid message or an unknown schema
/// version is not processed: it is rejected or sent to dead-letter, never discarded silently.
/// </para>
/// <para>
/// Each implementation defines and documents what happens to a message whose processing fails, the order and
/// concurrency of processing, the exceptions it throws, repeated calls to subscribe or unsubscribe and the messages
/// in process when unsubscribing. The content must not be written to logs, traces or metrics.
/// </para>
/// </remarks>
public interface IMessageSubscriber
{
    /// <summary>
    /// Starts receiving and processing the messages of the queue.
    /// </summary>
    /// <param name="cancellationToken">
    /// The token to cancel this call, not an established subscription.
    /// If it is already canceled, no message is processed.
    /// </param>
    /// <returns>
    /// A task that represents the operation. It does not wait for the subscription to end.
    /// </returns>
    Task SubscribeAsync(CancellationToken cancellationToken = default);
    /// <summary>
    /// Stops receiving messages. Messages not yet received stay in the queue.
    /// </summary>
    /// <param name="cancellationToken">
    /// The token to cancel the operation.
    /// If it is already canceled, the subscription does not change.
    /// </param>
    /// <returns>
    /// A task that represents the operation.
    /// </returns>
    Task UnsubscribeAsync(CancellationToken cancellationToken = default);
}
