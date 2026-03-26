using Domain.Aggregates.TextChannel;
using Domain.Aggregates.User;
using Domain.Aggregates.VoiceChannel;
using Domain.Entities;
using Domain.Specifications;
using Domain.Utils;

namespace Domain.Aggregates.Server;

/// <summary>
/// Идентификатор <see cref="Server">сервера</see>
/// </summary>
public class ServerId : GuidIdentity
{
    /// <summary>
    /// Конструктор
    /// </summary>
    /// <param name="id">идентификатор</param>
    public ServerId(Guid id) : base(id)
    {
    }
}

/// <summary>
/// Сервер
/// </summary>
public class Server
{
    /// <summary>
    /// Идентификатор сервера
    /// </summary>
    public ServerId Id { get; }

    /// <summary>
    /// Идентификатор владельца сервера
    /// </summary>
    public UserId Owner { get; private set; }

    /// <summary>
    /// Название сервера
    /// </summary>
    public string Name { get; private set; }


    private readonly IList<TextChannelId> textChannels = new List<TextChannelId>();


    private readonly IList<VoiceChannelId> voiceChannels = new List<VoiceChannelId>();

    /// <summary>
    /// Список идентификаторов текстовых каналов
    /// </summary>
    public IReadOnlyCollection<TextChannelId> TextChannels => textChannels.AsReadOnly();

    /// <summary>
    /// Список идентификаторов голосовых каналов
    /// </summary>
    public IReadOnlyCollection<VoiceChannelId> VoiceChannels => voiceChannels.AsReadOnly();

    /// <summary>
    /// Конструктор
    /// </summary>
    /// <param name="id">Идентификатор сервера</param>
    /// <param name="owner">Идентификатор владельца сервера</param>
    /// <param name="name">Название сервера</param>
    /// <param name="textChannels">Список текстовых каналов сервера</param>
    /// <param name="voiceChannels">Список голосовых каналов сервера</param>
    private Server(
        ServerId id,
        UserId owner,
        string name,
        List<TextChannelId>? textChannels = null,
        List<VoiceChannelId>? voiceChannels = null)
    {
        Id = id;
        Owner = owner;
        Name = name;
        if (textChannels != null)
            this.textChannels = new List<TextChannelId>(textChannels);
        if (voiceChannels != null)
            this.voiceChannels = new List<VoiceChannelId>(voiceChannels);
    }

    /// <summary>
    /// Создание сервера
    /// </summary>
    /// <param name="id">Идентификатор сервера</param>
    /// <param name="owner">Идентификатор владельца сервера</param>
    /// <param name="name">Название сервера</param>
    /// <param name="textChannels">Список текстовых каналов сервера</param>
    /// <param name="voiceChannels">Список голосовых каналов сервера</param>
    /// <returns>Результат создания сервера</returns>
    public static Result<Server> Create(
        ServerId id,
        UserId owner,
        string name,
        List<TextChannelId>? textChannels = null,
        List<VoiceChannelId>? voiceChannels = null
    )
    {
        var validationResult = new List<Func<Result>>
        {
            () => new NotNullSpecification("идентификатор сервера").Validate(id),
            () => new NotNullSpecification("идентификатор владельца").Validate(owner),
            () => ValidateName(name)
        }.GetResultOrFirstFailure();
        if (validationResult.IsFailure)
            return Result<Server>.Failure(validationResult.Error);
        var server = new Server(id, owner, name, textChannels, voiceChannels);
        return Result<Server>.Success(server);
    }

    /// <summary>
    /// Валидация названия сервера
    /// </summary>
    /// <param name="name">название сервера</param>
    /// <returns>Результат валидации</returns>
    private static Result ValidateName(string name)
    {
        return new NotNullOrWhiteSpaceSpecification("Название сервера").Validate(name);
    }

    /// <summary>
    /// Изменить название сервера
    /// </summary>
    /// <param name="name">новое название сервера</param>
    /// <returns>Результат валидации</returns>
    public Result SetName(string name)
    {
        var validationResult = ValidateName(name);
        if (validationResult.IsFailure)
            return validationResult;
        Name = name;
        return Result.Success();
    }

    /// <summary>
    /// Создание текстового канала
    /// </summary>
    /// <param name="textChannelId">Идентификатор текстового канала</param>
    /// <param name="name">название текстового канала</param>
    /// <param name="isPrivate">флаг частного канала</param>
    /// <returns>Результат создания текстового канала</returns>
    public Result<TextChannel.TextChannel> CreateTextChannel(
        TextChannelId textChannelId,
        string name,
        bool isPrivate = false
    )
    {
        if (TextChannels.Count + 1 > 200)
            return Result<TextChannel.TextChannel>.Failure("Сервер не может иметь более 200 текстовых каналов.");
        var result = TextChannel.TextChannel.Create(
            textChannelId,
            name,
            Id,
            isPrivate
        );
        if (result.IsFailure)
            return result;

        textChannels.Add(result.Value.Id);
        return result;
    }

    /// <summary>
    /// Создание голосового канала
    /// </summary>
    /// <param name="voiceChannelId">Идентификатор голосового канала</param>
    /// <param name="name">название голосового канала</param>
    /// <param name="isPrivate">флаг частного канала</param>
    /// <returns>Результат создания голосового канала</returns>
    public Result<VoiceChannel.VoiceChannel> CreateVoiceChannel(
        VoiceChannelId voiceChannelId,
        string name,
        bool isPrivate = false
    )
    {
        if (VoiceChannels.Count + 1 > 200)
            return Result<VoiceChannel.VoiceChannel>.Failure("Сервер не может иметь более 200 голосовых каналов.");
        var result = VoiceChannel.VoiceChannel.Create(
            voiceChannelId,
            name,
            Id,
            isPrivate
        );
        if (result.IsFailure)
            return result;
        voiceChannels.Add(result.Value.Id);
        return result;
    }

    /// <summary>
    /// Удалить текстовый канал
    /// </summary>
    /// <param name="channel">текстовый канал</param>
    /// <returns>Результат удаления</returns>
    public Result DeleteTextChannel(
        TextChannel.TextChannel channel
    )
    {
        ArgumentNullException.ThrowIfNull(channel);
        if (!TextChannels.Contains(channel.Id))
            return Result.Failure("На сервере нет этого канала.");
        textChannels.Remove(channel.Id);
        return Result.Success();
    }

    /// <summary>
    /// Удалить голосовой канал
    /// </summary>
    /// <param name="channel">голосовой канал</param>
    /// <returns>Результат удаления голосового канала</returns>
    public Result DeleteVoiceChannel(
        VoiceChannel.VoiceChannel channel
    )
    {
        ArgumentNullException.ThrowIfNull(channel);
        if (!VoiceChannels.Contains(channel.Id))
            return Result.Failure("На сервере нет этого канала.");
        voiceChannels.Remove(channel.Id);
        return Result.Success();
    }
}
