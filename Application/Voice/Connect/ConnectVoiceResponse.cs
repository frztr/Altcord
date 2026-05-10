namespace ApplicationLayer.Voice.Connect;

public sealed record ConnectVoiceResponse(
    string LiveKitUrl,
    string Token,
    Guid VoiceChatId);