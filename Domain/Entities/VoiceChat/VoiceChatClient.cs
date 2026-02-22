using Domain.Aggregates.Client;
using Domain.Aggregates.User;
using Domain.Specifications;
using Domain.Utils;

namespace Domain.Entities.VoiceChat;

/// <summary>
/// Клиент голосового чата
/// </summary>
public class VoiceChatClient
{
    /// <summary>
    /// Идентификатор пользователя
    /// </summary>
    public UserId UserId { get; }

    /// <summary>
    /// Идентификатор клиента
    /// </summary>
    public ClientId ClientId { get; }

    /// <summary>
    /// Конструктор
    /// </summary>
    /// <param name="userId">идентификатор пользователя</param>
    /// <param name="clientId">идентификатор клиента</param>
    private VoiceChatClient(
        UserId userId,
        ClientId clientId
    )
    {
        UserId = userId;
        ClientId = clientId;
    }

    /// <summary>
    /// Создание голосового чата клиента
    /// </summary>
    /// <param name="userId">идентификатор пользователя</param>
    /// <param name="clientId">идентификатор клиента</param>
    /// <returns>результат создания клиента голосового чата</returns>
    public static Result<VoiceChatClient> Create(
        UserId userId,
        ClientId clientId)
    {
        Result validationResult = new List<Func<Result>>()
        {
            () => new NotNullValueSpecification("идентификатор пользователя").validate(userId),
            () => new NotNullValueSpecification("идентификатор клиента").validate(clientId)
        }.GetResultOrFirstFailure();
        if (validationResult.IsFailure)
            return Result<VoiceChatClient>.Failure(validationResult.Error);

        return Result<VoiceChatClient>.Success(new VoiceChatClient(userId, clientId));
    }
}