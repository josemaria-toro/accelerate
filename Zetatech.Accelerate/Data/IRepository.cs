using System.Linq.Expressions;

namespace Zetatech.Accelerate.Data;

/// <summary>
/// Reads and writes the entities of one type.
/// Each operation saves its own changes.
/// An instance cannot be used concurrently.
/// </summary>
/// <remarks>
/// Each implementation defines and documents the exceptions it throws and the outcome when no entity has a given identifier.
/// </remarks>
/// <typeparam name="TEntity">
/// The type of the entities.
/// </typeparam>
public interface IRepository<TEntity> where TEntity : BaseEntity
{
    /// <summary>
    /// Inserts several entities, or none of them when one cannot be stored.
    /// Each one receives the values that <see cref="InsertAsync"/> assigns.
    /// Related entities are not inserted.
    /// </summary>
    /// <param name="entities">
    /// The entities to insert.
    /// </param>
    /// <param name="cancellationToken">
    /// A token to cancel the operation.
    /// </param>
    /// <returns>
    /// The inserted entities, in the given order.
    /// </returns>
    Task<IReadOnlyList<TEntity>> BulkInsertAsync(IEnumerable<TEntity> entities, CancellationToken cancellationToken = default);
    /// <summary>
    /// Updates several entities, or none of them when one cannot be updated.
    /// Each one follows the rules of <see cref="UpdateAsync"/>.
    /// </summary>
    /// <param name="entities">
    /// The identifiers of the entities and the values to write.
    /// </param>
    /// <param name="cancellationToken">
    /// A token to cancel the operation.
    /// </param>
    /// <returns>
    /// The stored entities, in the given order.
    /// </returns>
    Task<IReadOnlyList<TEntity>> BulkUpdateAsync(IEnumerable<TEntity> entities, CancellationToken cancellationToken = default);
    /// <summary>
    /// Deletes an entity.
    /// </summary>
    /// <param name="id">
    /// The identifier of the entity.
    /// </param>
    /// <param name="cancellationToken">
    /// A token to cancel the operation.
    /// </param>
    /// <returns>
    /// A task that represents the operation.
    /// </returns>
    Task DeleteAsync(Guid id, CancellationToken cancellationToken = default);
    /// <summary>
    /// Deletes every entity that satisfies an expression, or none of them when one cannot be deleted.
    /// </summary>
    /// <param name="expression">
    /// The condition of the entities to delete.
    /// </param>
    /// <param name="cancellationToken">
    /// A token to cancel the operation.
    /// </param>
    /// <returns>
    /// The number of deleted entities.
    /// </returns>
    Task<int> DeleteAsync(Expression<Func<TEntity, bool>> expression, CancellationToken cancellationToken = default);
    /// <summary>
    /// Inserts an entity with a new identifier and the current dates.
    /// Related entities are not inserted.
    /// </summary>
    /// <param name="entity">
    /// The entity to insert.
    /// </param>
    /// <param name="cancellationToken">
    /// A token to cancel the operation.
    /// </param>
    /// <returns>
    /// The inserted entity.
    /// </returns>
    Task<TEntity> InsertAsync(TEntity entity, CancellationToken cancellationToken = default);
    /// <summary>
    /// Selects every entity that satisfies an expression.
    /// </summary>
    /// <param name="expression">
    /// The condition of the entities.
    /// </param>
    /// <param name="cancellationToken">
    /// A token to cancel the operation.
    /// </param>
    /// <returns>
    /// The matching entities.
    /// </returns>
    Task<IReadOnlyList<TEntity>> SelectAsync(Expression<Func<TEntity, bool>> expression, CancellationToken cancellationToken = default);
    /// <summary>
    /// Selects an entity.
    /// </summary>
    /// <param name="id">
    /// The identifier of the entity.
    /// </param>
    /// <param name="cancellationToken">
    /// A token to cancel the operation.
    /// </param>
    /// <returns>
    /// The entity.
    /// </returns>
    Task<TEntity> SelectAsync(Guid id, CancellationToken cancellationToken = default);
    /// <summary>
    /// Selects a page of the entities that satisfy an expression, ordered by creation date and identifier.
    /// </summary>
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
    Task<IReadOnlyList<TEntity>> SelectAsync(Expression<Func<TEntity, bool>> expression, int page, int pageSize = 10, CancellationToken cancellationToken = default);
    /// <summary>
    /// Writes the values of an entity that are not null and sets its update date.
    /// The identifier, the creation date, the creator and related entities do not change.
    /// </summary>
    /// <param name="entity">
    /// The identifier of the entity and the values to write.
    /// </param>
    /// <param name="cancellationToken">
    /// A token to cancel the operation.
    /// </param>
    /// <returns>
    /// The stored entity.
    /// </returns>
    Task<TEntity> UpdateAsync(TEntity entity, CancellationToken cancellationToken = default);
}
