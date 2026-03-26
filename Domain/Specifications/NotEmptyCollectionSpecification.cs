using System.Collections;
using Domain.Utils;

namespace Domain.Specifications;

/// <summary>
/// Спецификация проверки коллекции на пустотность
/// </summary>
/// <param name="propName">имя объекта, использующееся для уведомления об ошибке при провале валидации</param>
public class NotEmptyCollectionSpecification(string propName) : Specification<ICollection>
{
    /// <summary>
    /// Провалидировать коллекцию
    /// </summary>
    /// <param name="value">коллекция для валидации</param>
    /// <returns>результат валидации</returns>
    public override Result Validate(ICollection? value)
    {
        if (value == null || value.Count == 0)
            return Result.Failure($"{propName.BeginWithUpperCase()} не может быть пустым.");
        return Result.Success();
    }
}
