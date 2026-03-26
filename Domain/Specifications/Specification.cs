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

/// <summary>
/// Функции для работы со спецификациями
/// </summary>
public static class SpecificationFunctions
{
    /// <summary>
    /// Добавление спецификаций в цепочку
    /// </summary>
    /// <param name="current">первая спецификация</param>
    /// <param name="specification">последующая спецификация</param>
    /// <typeparam name="T">тип объекта спецификации</typeparam>
    /// <returns>результат валидации спецификаций</returns>
    public static Specification<T> Add<T>(this Specification<T> current, Specification<T> specification)
    {
        if (current is null)
            return specification;
        if (specification is null)
            return current;
        return new BeltSpecification<T>(current, specification);
    }

    /// <summary>
    /// Спецификация состоящая из двух спецификаций
    /// </summary>
    /// <param name="first">первая спецификация</param>
    /// <param name="second">вторая спецификация</param>
    /// <typeparam name="T">тип объекта спецификации</typeparam>
    private class BeltSpecification<T>(
        Specification<T> first,
        Specification<T> second) : Specification<T>
    {
        /// <summary>
        /// Провалидировать объект(значение)
        /// </summary>
        /// <param name="value">значение для валидации</param>
        /// <returns>результат валидации</returns>
        public override Result Validate(T value)
        {
            var firstResult = first.Validate(value);
            var secondResult = second.Validate(value);
            if (firstResult.IsFailure)
                return firstResult;
            if (secondResult.IsFailure)
                return secondResult;
            return Result.Success();
        }
    }
}
