using Domain.Aggregates.CallAggregate;
using Domain.Aggregates.Chat;
using Domain.Aggregates.User;
using Domain.Utils;

namespace Domain.Aggregates.Room;

/// <summary>
/// Интерфейс комнаты
/// </summary>
public interface IRoom : IChat
{
    /// <summary>
    /// Идентификатор комнаты
    /// </summary>
    RoomId Id { get; }

    /// <summary>
    /// Список идентификаторов пользователей комнаты
    /// </summary>
    IReadOnlyCollection<UserId> Users { get; }

    /// <summary>
    /// Начать новый звонок в комнате
    /// </summary>
    /// <returns>результат начала звонка</returns>
    Result<Call> BeginNewCall();

    /// <summary>
    /// Идентификатор активного звонка комнаты
    /// </summary>
    public CallId? ActiveCallId { get; set; }

    /// <summary>
    /// Проверить наличие пользователя в комнате
    /// </summary>
    /// <param name="user">пользователь</param>
    /// <returns><c>true/false</c></returns>
    bool HasMember(User.User user);
}
