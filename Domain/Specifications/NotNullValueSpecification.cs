using Domain.Utils;

namespace Domain.Specifications;

/// <summary>
/// Проверка значения на null. Также проверяет строку на empty.
/// </summary>
/// <param name="valueName">имя объекта, использующееся для уведомления об ошибке при провале валидации</param>
public class NotNullValueSpecification(string valueName) : Specification<object>
{
    /// <summary>
    /// Провалидировать объект
    /// </summary>
    /// <param name="value">объект для валидации</param>
    /// <returns>результат валидации</returns>
    public override Result validate(object? value)
    {
        if (value == null ||
            (value is string s && string.IsNullOrEmpty(s))
           )
            return Result.Failure($"{valueName.BeginWithUpperCase()} не может быть пустым.");
        return Result.Success();
    }
}
