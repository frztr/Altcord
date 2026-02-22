using Domain.Aggregates.Server;
using Domain.Aggregates.VoiceChannel;
using Domain.Utils;

public class VoiceChannelTests
{
    [Fact]
    public void VoiceChannelCreateSuccess()
    {
        VoiceChannelId voiceChannelId = new VoiceChannelId(Guid.NewGuid());
        VoiceChannel voiceChannel = VoiceChannel.Create(
            voiceChannelId,
            "voiceChannelName",
            new ServerId(Guid.NewGuid()),
            true
        ).Value;
        Assert.Equal(voiceChannelId, voiceChannel.Id);
        Assert.Equal(voiceChannelId, voiceChannel.VoiceChatId);
        Assert.NotNull(voiceChannel.Clients);
    }

    [Fact]
    public void VoiceChannelCreateFailValidationError()
    {
        VoiceChannelId voiceChannelId = new VoiceChannelId(Guid.NewGuid());
        Result<VoiceChannel> voiceChannelCreateResult = VoiceChannel.Create(
            voiceChannelId,
            "",
            new ServerId(Guid.NewGuid()),
            true
        );
        Assert.True(voiceChannelCreateResult.IsFailure);
        Assert.Equal("Имя канала не может быть пустым.", voiceChannelCreateResult.Error);
    }
}