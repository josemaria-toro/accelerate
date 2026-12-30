using System.Linq.Expressions;

namespace Zetatech.Accelerate.Data;

/// <summary>
/// Reads and writes entities of several types and saves their changes together.
/// Changes are pending until they are committed. Disposing it discards the pending changes.
/// An instance cannot be used concurrently.
/// </summary>
/// <remarks>
/// Each implementation defines and documents the exceptions it throws, the outcome when no entity has a given identifier,
/// whether selections include pending changes and which changes remain pending after a failed commit.
/// </remarks>
public interface IUnitOfWork : IAsyncDisposable
{
    /// <summary>
    /// Saves all the pending changes, or none of them when one cannot be saved.
    /// </summary>
    /// <param name="cancellationToken">
    /// A token to cancel the operation.
    /// </param>
    /// <returns>
    /// A task that represents the operation.
    /// </returns>
    Task CommitAsync(CancellationToken cancellationToken = default);
    /// <summary>
    /// Deletes an entity.
    /// </summary>
    /// <typeparam name="TEntity">
    /// The type of the entities.
    /// </typeparam>
    /// <param name="id">
    /// The identifier of the entity.
    /// </param>
    /// <param name="cancellationToken">
    /// A token to cancel the operation.
    /// </param>
    /// <returns>
    /// A task that represents the operation.
    /// </returns>
    Task DeleteAsync<TEntity>(Guid id, CancellationToken cancellationToken = default) where TEntity : BaseEntity;
    /// <summary>
    /// Deletes every entity that satisfies an expression.
    /// </summary>
    /// <typeparam name="TEntity">
    /// The type of the entities.
    /// </typeparam>
    /// <param name="expression">
    /// The condition of the entities to delete.
    /// </param>
    /// <param name="cancellationToken">
    /// A token to cancel the operation.
    /// </param>
    /// <returns>
    /// The number of entities to delete.
    /// </returns>
    Task<int> DeleteAsync<TEntity>(Expression<Func<TEntity, bool>> expression, CancellationToken cancellationToken = default) where TEntity : BaseEntity;
    /// <summary>
    /// Inserts an entity with a new identifier and the current dates.
    /// Related entities are not inserted.
    /// </summary>
    /// <typeparam name="TEntity">
    /// The type of the entities.
    /// </typeparam>
    /// <param name="entity">
    /// The entity to insert.
    /// </param>
    /// <param name="cancellationToken">
    /// A token to cancel the operation.
    /// </param>
    /// <returns>
    /// The entity to be inserted.
    /// </returns>
    Task<TEntity> InsertAsync<TEntity>(TEntity entity, CancellationToken cancellationToken = default) where TEntity : BaseEntity;
    /// <summary>
    /// Discards all the pending changes.
    /// </summary>
    /// <param name="cancellationToken">
    /// A token to cancel the operation.
    /// </param>
    /// <returns>
    /// A task that represents the operation.
    /// </returns>
    Task RollbackAsync(CancellationToken cancellationToken = default);
    /// <summary>
    /// Selects every entity that satisfies an expression.
    /// </summary>
    /// <typeparam name="TEntity">
    /// The type of the entities.
    /// </typeparam>
    /// <param name="expression">
    /// The condition of the entities.
    /// </param>
    /// <param name="cancellationToken">
    /// A token to cancel the operation.
    /// </param>
    /// <returns>
    /// The matching entities.
    /// </returns>
    Task<IReadOnlyList<TEntity>> SelectAsync<TEntity>(Expression<Func<TEntity, bool>> expression, CancellationToken cancellationToken = default) where TEntity : BaseEntity;
    /// <summary>
    /// Selects an entity.
    /// </summary>
    /// <typeparam name="TEntity">
    /// The type of the entities.
    /// </typeparam>
    /// <param name="id">
    /// The identifier of the entity.
    /// </param>
    /// <param name="cancellationToken">
    /// A token to cancel the operation.
    /// </param>
    /// <returns>
    /// The entity.
    /// </returns>
    Task<TEntity> SelectAsync<TEntity>(Guid id, CancellationToken cancellationToken = default) where TEntity : BaseEntity;
    /// <summary>
    /// Selects a page of the entities that satisfy an expression, ordered by creation date and identifier.
    /// </summary>
    /// <typeparam name="TEntity">
    /// The type of the entities.
    /// </typeparam>
    /// <param name="expression">
    /// The condition of the entities.
    /// </param>
    /// <param name="page">
    /// The page number, starting at 1.
    /// </param>
    /// <param name="pageSize">
    /// The size of the page: 10, 25, 50 or 100.
    /// </param>
    /// <param name="cancellationToken">
    /// A token to cancel the operation.
    /// </param>
    /// <returns>
    /// The entities of the page.
    /// </returns>
    Task<IReadOnlyList<TEntity>> SelectAsync<TEntity>(Expression<Func<TEntity, bool>> expression, int page, int pageSize = 10, CancellationToken cancellationToken = default) where TEntity : BaseEntity;
    /// <summary>
    /// Writes the values of an entity that are not null and sets its update date.
    /// The identifier, the creation date, the creator and related entities do not change.
    /// </summary>
    /// <typeparam name="TEntity">
    /// The type of the entities.
    /// </typeparam>
    /// <param name="entity">
    /// The identifier of the entity and the values to write.
    /// </param>
    /// <param name="cancellationToken">
    /// A token to cancel the operation.
    /// </param>
    /// <returns>
    /// The entity with its changes.
    /// </returns>
    Task<TEntity> UpdateAsync<TEntity>(TEntity entity, CancellationToken cancellationToken = default) where TEntity : BaseEntity;
}
