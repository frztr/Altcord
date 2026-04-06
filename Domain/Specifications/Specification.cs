using Domain.Utils;

namespace Domain.Specifications;

/// <summary>
/// Абстрактный класс спецификации для валидации объектов и значений
/// </summary>
/// <typeparam name="T"></typeparam>
public abstract class Specification<T>
{
    /// <summary>
    /// Провалидировать объект(значение)
    /// </summary>
    /// <param name="value">значение для валидации</param>
    /// <returns>результат валидации</returns>
    public abstract Result Validate(T value);
}
