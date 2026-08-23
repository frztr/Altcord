using Domain.Entities;

namespace Domain.Aggregates.User;

/// <summary>
/// Идентификатор <see cref="User"/>
/// </summary>
public class UserId : GuidIdentity
{
    /// <inheritdoc />
    public UserId(Guid id) : base(id)
    {
    }
}
