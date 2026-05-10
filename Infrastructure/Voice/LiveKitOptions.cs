using ApplicationLayer.Voice;

namespace Infrastructure.Voice;

public class LiveKitOptions : IVoiceConnectionOptions
{
    public string ApiKey { get; set; } = string.Empty;
    
    public string ApiSecret { get; set; } = string.Empty;
    
    public string PublicUrl { get; set; } = string.Empty;
}