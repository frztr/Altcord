public abstract class AbstractIdentity<T>
{
    public T Value { get; }
    public AbstractIdentity(T id)
    {
        this.Value = id;
    }
}