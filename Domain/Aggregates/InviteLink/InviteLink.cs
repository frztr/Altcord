using Domain.Aggregates.Server;
using Domain.Entities;
using Domain.Specifications;
using Domain.Utils;

namespace Domain.Aggregates.InviteLink;

/// <summary>
/// Идентификатор для <see cref="InviteLink"/>
/// </summary>
public class InviteLinkId : AbstractIdentity<Guid>
{
    /// <summary>
    /// Конструктор
    /// </summary>
    /// <param name="id">Идентификатор</param>
    public InviteLinkId(Guid id) : base(id)
    {
    }
}

/// <summary>
/// Приглашение на сервер для пользователя
/// </summary>
public class InviteLink
{
    /// <summary>
    /// Идентификатор приглашения
    /// </summary>
    public InviteLinkId Id { get; }

    /// <summary>
    /// Идентификатор сервера
    /// </summary>
    public ServerId ServerId { get; }

    /// <summary>
    /// Время истечения приглашения
    /// </summary>
    public DateTime? Expired { get; }

    /// <summary>
    /// Конструктор
    /// </summary>
    /// <param name="id"><see cref="Id">Идентификатор приглашения</see></param>
    /// <param name="serverId"><see cref="ServerId">Идентификатор сервера</see></param>
    /// <param name="expired"><see cref="Expired">Время истечения приглашения</see></param>
    private InviteLink(
        InviteLinkId id,
        ServerId serverId,
        DateTime? expired = null
    )
    {
        Id = id;
        ServerId = serverId;
        Expired = expired;
    }

    /// <summary>
    /// Фабрика для создания приглашения на сервер
    /// </summary>
    /// <param name="id"><see cref="Id">Идентификатор приглашения</see></param>
    /// <param name="serverId"><see cref="ServerId">Идентификатор сервера</see></param>
    /// <param name="expired"><see cref="Expired">Время истечения приглашения</see></param>
    /// <returns>Результат создания приглашения</returns>
    public static Result<InviteLink> Create(
        InviteLinkId id,
        ServerId serverId,
        DateTime? expired = null)
    {
        var validationResult = new List<Func<Result>>
        {
            () => new NotNullValueSpecification("идентификатор приглашения").validate(id),
            () => new NotNullValueSpecification("идентификатор сервера").validate(serverId)
        }.GetResultOrFirstFailure();
        if (validationResult.IsFailure)
            return Result<InviteLink>.Failure(validationResult.Error);
        var inviteLink = new InviteLink(id, serverId, expired);
        return Result<InviteLink>.Success(inviteLink);
    }
}