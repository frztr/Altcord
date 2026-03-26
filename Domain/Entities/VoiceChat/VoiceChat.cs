using System.Collections.ObjectModel;
using Domain.Aggregates.Client;
using Domain.Specifications;
using Domain.Utils;

namespace Domain.Entities.VoiceChat;

/// <summary>
/// Идентификатор голосового чата
/// </summary>
public interface IVoiceChatId : IIdentity<Guid>
{
}

/// <summary>
/// Интерфейс голосового чата
/// </summary>
public interface IVoiceChat
{
    /// <summary>
    /// Идентификатор голосового чата
    /// </summary>
    public IVoiceChatId Id { get; }

    /// <summary>
    /// Список клиентов голосового канала
    /// </summary>
    public ReadOnlyCollection<VoiceChatClient> Clients { get; }

    /// <summary>
    /// Подключиться к голосовому каналу
    /// </summary>
    /// <param name="client">клиент пользователя</param>
    /// <returns>результат подключения</returns>
    public Result Connect(Client client);

    /// <summary>
    /// Отключиться от голосового канала
    /// </summary>
    /// <param name="client">клиент пользователя</param>
    /// <returns>результат отключения</returns>
    public Result Disconnect(Client client);
}

/// <summary>
/// Голосовой чат
/// </summary>
public class VoiceChat : IVoiceChat
{
    private readonly List<VoiceChatClient> clients = new();

    /// <summary>
    /// Идентификатор голосового чата
    /// </summary>
    public IVoiceChatId Id { get; }

    /// <summary>
    /// Список клиентов голосового канала
    /// </summary>
    public ReadOnlyCollection<VoiceChatClient> Clients => clients.AsReadOnly();

    /// <summary>
    /// Конструктор
    /// </summary>
    /// <param name="id">идентификатор голосового чата</param>
    /// <param name="clients">список активных клиентов чата</param>
    private VoiceChat(
        IVoiceChatId id,
        List<VoiceChatClient>? clients = null
    )
    {
        Id = id;
        if (clients != null) this.clients = clients;
    }

    /// <summary>
    /// Подключение клиента к голосовому чату
    /// </summary>
    /// <param name="client">клиент</param>
    /// <returns>результат подключения</returns>
    public Result Connect(Client client)
    {
        ArgumentNullException.ThrowIfNull(client);
        if (clients.Count() + 1 > 100)
            return Result.Failure("Клиентов голосового чата не может быть более 100.");
        if (clients.Select(x => x.ClientId).Contains(client.Id))
            return Result.Failure("Клиент уже подключен к этому голосовому чату.");
        Result<VoiceChatClient> voiceChatClientCreateResult = VoiceChatClient.Create(
            client.UserId,
            client.Id
        );

        if (voiceChatClientCreateResult.IsFailure)
            return Result.Failure(voiceChatClientCreateResult.Error);

        clients.Add(voiceChatClientCreateResult.Value);
        return Result.Success();
    }

    /// <summary>
    /// Отключение клиента от голосового чата
    /// </summary>
    /// <param name="client">клиент</param>
    /// <returns>результат отключения</returns>
    public Result Disconnect(Client client)
    {
        ArgumentNullException.ThrowIfNull(client);
        var voiceChatClient = clients.FirstOrDefault(x => x.ClientId.Equals(client.Id));
        if (voiceChatClient == null)
            return Result.Failure("Данный клиент не подключен к этому голосовому чату.");
        clients.Remove(voiceChatClient);
        return Result.Success();
    }

    /// <summary>
    /// Создать голосовой чат
    /// </summary>
    /// <param name="id">идентификатор чата</param>
    /// <param name="clients">список активных клиентов чата</param>
    /// <returns>результат создания голосового чата</returns>
    public static Result<VoiceChat> Create(
        IVoiceChatId id,
        List<Client>? clients = null
    )
    {
        var result = new NotNullSpecification("идентификатор голосового чата")
            .Validate(id);
        if (result.IsFailure)
            return Result<VoiceChat>.Failure(result.Error);

        List<VoiceChatClient>? voiceChatClients = null;

        if (clients != null)
        {
            List<Result<VoiceChatClient>> voiceChatClientsCreateResult =
                clients.Select(c => VoiceChatClient.Create(c.UserId, c.Id)).ToList();
            Result<VoiceChatClient>? failureResult = voiceChatClientsCreateResult.FirstOrDefault(r => r.IsFailure);
            if (failureResult != null)
                return Result<VoiceChat>.Failure($"Не удалось создать голосовой чат: {failureResult.Error}");
            voiceChatClients = voiceChatClientsCreateResult.Select(r => r.Value).ToList();
        }

        var voiceChat = new VoiceChat(id, voiceChatClients);
        return Result<VoiceChat>.Success(voiceChat);
    }
}
