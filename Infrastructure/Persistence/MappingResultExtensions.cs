namespace Infrastructure.Persistence;

public static class MappingResultExtensions
{
    public static T UnwrapOrThrow<T>(this Domain.Utils.Result<T> result, string context)
    {
        if (result.IsFailure) throw new InvalidOperationException($"Mapping failed ({context}): {result.Error}");
        return result.Value;
    }
}