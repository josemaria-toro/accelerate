using Zetatech.Accelerate.Data;

namespace Zetatech.Accelerate.Tests;

public sealed class BaseEntityTests
{
    [Fact]
    public void Entity_ByDefault_HasNoIdentifiers()
    {
        SampleEntity entity = new();

        Assert.Equal(Guid.Empty, entity.Id);
        Assert.Equal(Guid.Empty, entity.CreatedBy);
        Assert.Equal(Guid.Empty, entity.UpdatedBy);
    }

    [Fact]
    public void Entity_KeepsItsValues()
    {
        Guid id = Guid.CreateVersion7();
        Guid creator = Guid.CreateVersion7();
        Guid updater = Guid.CreateVersion7();
        DateTimeOffset created = DateTimeOffset.UnixEpoch;
        DateTimeOffset updated = created.AddDays(1);

        SampleEntity entity = new()
        {
            CreatedAt = created,
            CreatedBy = creator,
            Id = id,
            UpdatedAt = updated,
            UpdatedBy = updater
        };

        Assert.Equal(created, entity.CreatedAt);
        Assert.Equal(creator, entity.CreatedBy);
        Assert.Equal(id, entity.Id);
        Assert.Equal(updated, entity.UpdatedAt);
        Assert.Equal(updater, entity.UpdatedBy);
    }

    private sealed class SampleEntity : BaseEntity
    {
    }
}
