namespace Domain.Entities;

/// <summary>
/// Идентификатор типа Guid
/// </summary>
public class GuidIdentity : AbstractIdentity<Guid>
{
    /// <summary>
    /// Конструктор идентификатора
    /// </summary>
    /// <param name="id">guid-идентификатор</param>
    /// <exception cref="ArgumentNullException">выбрасывается если Guid null или empty </exception>
    public GuidIdentity(Guid id) : base(id)
    {
        if (id == Guid.Empty)
            throw new ArgumentNullException(nameof(id));
    }
}
