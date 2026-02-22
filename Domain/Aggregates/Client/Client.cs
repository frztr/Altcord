using Domain.Aggregates.User;
using Domain.Entities;
using Domain.Entities.VoiceChat;
using Domain.Specifications;
using Domain.Utils;

namespace Domain.Aggregates.Client;

/// <summary>
/// Идентификатор <see cref="Client"/>
/// </summary>
public class ClientId : AbstractIdentity<Guid>
{
    /// <summary>
    /// Идентификатор <see cref="Client"/>
    /// </summary>
    /// <param name="id">Идентификатор</param>
    public ClientId(Guid id) : base(id)
    {
    }
}

/// <summary>
/// Клиент пользователя. Используется для подключения к голосовым чатам.
/// </summary>
public class Client
{
    /// <summary>
    /// Идентификатор
    /// </summary>
    public ClientId Id { get; }

    /// <summary>
    /// Идентификатор пользователя клиента
    /// </summary>
    public UserId UserId { get; }

    /// <summary>
    /// Идентификатор текущего голосового чата к которому клиент подключен
    /// </summary>
    public IVoiceChatId? VoiceChatId { get; set; }

    /// <summary>
    /// Конструктор
    /// </summary>
    /// <param name="id"><see cref="Id">Идентификатор</see></param>
    /// <param name="userId"><see cref="UserId">Идентификатор пользователя клиента</see></param>
    /// <param name="voiceChatId"><see cref="VoiceChatId">Идентификатор текущего голосового чата к которому клиент подключен</see></param>
    private Client(ClientId id, UserId userId, IVoiceChatId? voiceChatId = null)
    {
        Id = id;
        UserId = userId;
        VoiceChatId = voiceChatId;
    }

    /// <summary>
    /// Фабрика для создания клиента пользователя
    /// </summary>
    /// <param name="id"><see cref="Id">Идентификатор</see></param>
    /// <param name="userId"><see cref="UserId">Идентификатор пользователя клиента</see></param>
    /// <param name="voiceChatId"><see cref="VoiceChatId">Идентификатор текущего голосового чата к которому клиент подключен</see></param>
    /// <returns><see cref="Result">Результат создания клиента пользователя</see></returns>
    public static Result<Client> Create(ClientId id, UserId userId, IVoiceChatId? voiceChatId = null)
    {
        var result = new List<Func<Result>>
        {
            () => new NotNullValueSpecification("идентификатор клиента").validate(id),
            () => new NotNullValueSpecification("идентификатор пользователя").validate(userId)
        }.GetResultOrFirstFailure();
        if (result.IsFailure)
            return Result<Client>.Failure(result.Error);
        var client = new Client(id, userId, voiceChatId);
        return Result<Client>.Success(client);
    }
}