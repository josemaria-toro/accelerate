namespace Zetatech.Accelerate.Caching;

/// <summary>
/// Stores items for a limited time under unique, case-sensitive keys.
/// Items cannot be updated.
/// </summary>
/// <remarks>
/// Each implementation defines and documents the outcome of type mismatches, invalid arguments and concurrent calls.
/// Keys and items may be sensitive: implementations must not write them to logs, traces or metrics.
/// </remarks>
public interface ICache
{
    /// <summary>
    /// Adds an item.
    /// </summary>
    /// <remarks>
    /// An available item is never changed.
    /// Each implementation defines and documents whether adding its key fails or is ignored.
    /// </remarks>
    /// <param name="key">
    /// The unique key of the item.
    /// </param>
    /// <param name="item">
    /// The item to store.
    /// </param>
    /// <param name="lifetime">
    /// The time the item is available, or <see langword="null"/> to use the default lifetime, which each implementation documents.
    /// </param>
    /// <param name="cancellationToken">
    /// The token to cancel the operation.
    /// If it is already canceled, the cache is not changed.
    /// </param>
    /// <returns>
    /// A task that represents the operation.
    /// </returns>
    Task AddAsync(string key, object item, TimeSpan? lifetime = null, CancellationToken cancellationToken = default);
    /// <summary>
    /// Removes all the items.
    /// </summary>
    /// <remarks>
    /// Clearing an empty cache succeeds.
    /// </remarks>
    /// <param name="cancellationToken">
    /// The token to cancel the operation.
    /// If it is already canceled, the cache is not changed.
    /// </param>
    /// <returns>
    /// A task that represents the operation.
    /// </returns>
    Task ClearAsync(CancellationToken cancellationToken = default);
    /// <summary>
    /// Gets an item that has not expired.
    /// </summary>
    /// <remarks>
    /// Each implementation defines and documents the outcome when the key was never added, was removed or has expired.
    /// An expired or removed item is never returned.
    /// </remarks>
    /// <typeparam name="TItem">
    /// The type to return the item as.
    /// </typeparam>
    /// <param name="key">
    /// The key of the item.
    /// </param>
    /// <param name="cancellationToken">
    /// The token to cancel the operation.
    /// </param>
    /// <returns>
    /// A task whose result is the stored item.
    /// </returns>
    Task<TItem> GetAsync<TItem>(string key, CancellationToken cancellationToken = default);
    /// <summary>
    /// Removes an item that has not expired.
    /// </summary>
    /// <remarks>
    /// Other items are not affected.
    /// Each implementation defines and documents the outcome when the key has no available item.
    /// </remarks>
    /// <param name="key">
    /// The key of the item.
    /// </param>
    /// <param name="cancellationToken">
    /// The token to cancel the operation.
    /// If it is already canceled, the cache is not changed.
    /// </param>
    /// <returns>
    /// A task that represents the operation.
    /// </returns>
    Task RemoveAsync(string key, CancellationToken cancellationToken = default);
}
