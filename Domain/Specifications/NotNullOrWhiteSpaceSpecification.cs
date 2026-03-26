using Domain.Utils;

namespace Domain.Specifications;

/// <summary>
/// Проверка значения на null. Также проверяет строку на whitespace.
/// </summary>
public class NotNullOrWhiteSpaceSpecification(string valueName) : Specification<string>
{
    /// <summary>
    /// Провалидировать объект
    /// </summary>
    /// <param name="value">объект для валидации</param>
    /// <returns>результат валидации</returns>
    public override Result Validate(string? value)
    {
        Result baseValidationResult = new NotNullSpecification(valueName).Validate(value);
        if (baseValidationResult.IsFailure)
            return baseValidationResult;
        if (string.IsNullOrWhiteSpace(value))
            return Result.Failure($"{valueName.BeginWithUpperCase()} не может быть пустым.");
        return Result.Success();
    }
}
