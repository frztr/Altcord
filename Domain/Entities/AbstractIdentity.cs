namespace Domain.Entities;

/// <summary>
/// Интерфейс идентификатора
/// </summary>
public interface IIdentity
{
}

/// <summary>
/// Интерфейс идентификатора определенного типа
/// </summary>
/// <typeparam name="T">тип значения идентификатора</typeparam>
public interface IIdentity<T> : IIdentity
{
    /// <summary>
    /// Значение идентификатора
    /// </summary>
    public T Value { get; }
}

/// <summary>
/// Абстрактный идентификатор
/// </summary>
/// <param name="id">значение идентификатора</param>
/// <typeparam name="T">тип значения идентификатора</typeparam>
public abstract class AbstractIdentity<T>(T id) : IIdentity<T>
{
    /// <summary>
    /// значение идентификатора
    /// </summary>
    public T Value { get; } = id;

    /// <inheritdoc />
    public override bool Equals(object? obj)
    {
        if (obj == null || GetType() != obj.GetType()) return false;

        var value = Value;
        return value is not null && value.Equals(((AbstractIdentity<T>)obj).Value);
    }

    /// <inheritdoc />
    public override int GetHashCode()
    {
        return EqualityComparer<T>.Default.GetHashCode(Value ?? throw new InvalidOperationException());
    }
}
