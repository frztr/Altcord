using Domain.Aggregates.TextChannelAggregate;

public interface ITextChannelRepository
{
    public void getById(TextChannelId id);

    public TextChannelId getNextId();

    public void Add(TextChannel textChannel);

    public void Remove(TextChannel textChannel);

    public void Save(TextChannel textChannel);
}