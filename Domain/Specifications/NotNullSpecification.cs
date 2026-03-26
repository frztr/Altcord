using Domain.Utils;

namespace Domain.Specifications;

/// <summary>
/// Спецификация проверки объекта на null
/// </summary>
public class NotNullSpecification(string valueName) : Specification<object>
{

    /// <summary>
    /// Провалидировать объект
    /// </summary>
    /// <param name="value">объект для валидации</param>
    /// <returns>результат валидации</returns>
    public override Result Validate(object? value)
    {
        if (value == null)
            return Result.Failure($"{valueName.BeginWithUpperCase()} не может быть пустым.");
        return Result.Success();
    }

}
