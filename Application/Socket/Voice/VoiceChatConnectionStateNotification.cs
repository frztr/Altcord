using Domain.Aggregates.User;

namespace ApplicationLayer.Socket.Voice;

public sealed record VoiceChatConnectionStateNotification(
    IReadOnlyCollection<UserId> RecipientUserIds,
    string HubMethod,
    VoiceChatConnectionStateSocketDto Payload);