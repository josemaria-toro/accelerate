namespace Zetatech.Accelerate.Messaging;

/// <summary>
/// Publishes messages to queues.
/// </summary>
/// <remarks>
/// Each implementation validates the message against its contracts before publishing it.
/// It defines and documents the exceptions it throws, the outcome of invalid arguments and concurrent calls.
/// The content must not be written to logs, traces or metrics.
/// </remarks>
public interface IMessagePublisher
{
    /// <summary>
    /// Publishes content as a new message with its own identifier, the current date and the W3C trace and span
    /// identifiers of the current operation, which are empty when there is none.
    /// </summary>
    /// <remarks>
    /// The publication fails when the content does not satisfy its contract or the message cannot be added to the queue.
    /// </remarks>
    /// <typeparam name="TContent">
    /// The type of the content.
    /// </typeparam>
    /// <param name="queue">
    /// The name of the queue.
    /// </param>
    /// <param name="content">
    /// The content of the message. It must serialize to a JSON object.
    /// </param>
    /// <param name="cancellationToken">
    /// The token to cancel the operation.
    /// If it is already canceled, no message is added.
    /// </param>
    /// <returns>
    /// A task whose result is the identifier of the message.
    /// </returns>
    Task<Guid> PublishAsync<TContent>(string queue, TContent content, CancellationToken cancellationToken = default) where TContent : class;
}
