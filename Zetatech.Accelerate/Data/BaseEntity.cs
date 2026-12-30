namespace Zetatech.Accelerate.Data;

/// <summary>
/// The base class of persisted entities.
/// Repositories assign its identifier and dates.
/// </summary>
public abstract class BaseEntity
{
    /// <summary>
    /// Gets or sets the creation date, in UTC.
    /// </summary>
    public DateTimeOffset CreatedAt { get; set; }
    /// <summary>
    /// Gets or sets the identifier of the user who created the entity, or <see cref="Guid.Empty"/> when it is not known.
    /// </summary>
    public Guid CreatedBy { get; set; }
    /// <summary>
    /// Gets or sets the unique identifier, a UUIDv7.
    /// </summary>
    public Guid Id { get; set; }
    /// <summary>
    /// Gets or sets the date of the last update, in UTC.
    /// </summary>
    public DateTimeOffset UpdatedAt { get; set; }
    /// <summary>
    /// Gets or sets the identifier of the user who last updated the entity, or <see cref="Guid.Empty"/> when it is not known.
    /// </summary>
    public Guid UpdatedBy { get; set; }
}
