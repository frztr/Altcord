using Domain.Aggregates.ChatAggregate;

namespace Domain.Events;

public class ChatDestroyEvent(ChatId chatId) : IDomainEvent{}