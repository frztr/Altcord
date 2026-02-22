namespace Domain.Utils;

/// <summary>
/// Интерфейс для представления результата выполнения без объекта
/// </summary>
/// <typeparam name="T"></typeparam>
public interface IResult<out T>
{
    /// <summary>
    /// Флаг успешного результата
    /// </summary>
    bool IsSuccess { get; }

    /// <summary>
    /// Значение при успешном выполнении операции
    /// </summary>
    T Value { get; }

    /// <summary>
    /// Ошибка при неуспешном выполнении операции
    /// </summary>
    string Error { get; }
}

/// <summary>
/// Класс для представления результата выполнения без объекта
/// </summary>
public class Result
{
    /// <summary>
    ///     Конструктор результата
    /// </summary>
    /// <param name="isSuccess">Успешен ли результат</param>
    /// <param name="error">Текст ошибки</param>
    /// <exception cref="InvalidOperationException">Ошибка создания результата</exception>
    protected Result(bool isSuccess, string error)
    {
        if (isSuccess && !string.IsNullOrEmpty(error))
            throw new InvalidOperationException("Успешный результат не может содержать ошибку");
        if (!isSuccess && string.IsNullOrEmpty(error))
            throw new InvalidOperationException("Неуспешный результат должен содержать ошибку");

        IsSuccess = isSuccess;
        Error = error;
    }

    /// <summary>
    ///     Успешен ли результат
    /// </summary>
    public bool IsSuccess { get; }

    /// <summary>
    ///     Результат с ошибкой
    /// </summary>
    public bool IsFailure => !IsSuccess;

    /// <summary>
    ///     Текст ошибки
    /// </summary>
    public string Error { get; }

    /// <summary>
    ///     Успешное выполнение
    /// </summary>
    /// <returns>
    ///     <see cref="Result" />
    /// </returns>
    public static Result Success()
    {
        return new Result(true, string.Empty);
    }

    /// <summary>
    ///     Выполнение завершилось с ошибкой
    /// </summary>
    /// <param name="error"></param>
    /// <returns>
    ///     <see cref="Result" />
    /// </returns>
    public static Result Failure(string error)
    {
        return new Result(false, error);
    }
}

/// <summary>
///     Класс для представления результата
/// </summary>
/// <typeparam name="T">Тип объекта результата выполнения</typeparam>
public class Result<T> : Result, IResult<T>
{
    /// <summary>
    ///     Результат выполнения, если успешно
    /// </summary>
    private readonly T? _value;

    /// <summary>
    ///     Конструктор результата с объектом
    /// </summary>
    /// <param name="isSuccess"></param>
    /// <param name="value"></param>
    /// <param name="error"></param>
    protected Result(bool isSuccess, T? value, string error) : base(isSuccess, error)
    {
        _value = value;
    }

    /// <summary>
    ///     Извлечение значения результата если успешно.
    /// </summary>
    /// <exception cref="InvalidOperationException">Нельзя получить значение из неуспешного результата</exception>
    public T Value
    {
        get
        {
            if (!IsSuccess)
                throw new InvalidOperationException("Нельзя получить значение из неуспешного результата");
            return _value!;
        }
    }

    /// <summary>
    ///     Создать успешный <see cref="Result" />
    /// </summary>
    /// <param name="value">Значение результата выполнения</param>
    /// <returns>
    ///     <see cref="Result{T}" />
    /// </returns>
    public static Result<T> Success(T? value)
    {
        return new Result<T>(true, value, string.Empty);
    }

    /// <summary>
    ///     Создать <see cref="Result" /> с ошибкой
    /// </summary>
    /// <param name="error">Текст ошибки</param>
    /// <returns>
    ///     <see cref="Result{T}" />
    /// </returns>
    public new static Result<T> Failure(string error)
    {
        return new Result<T>(false, default, error);
    }
}

/// <summary>
/// Класс для работы с <see cref="Result"/>
/// </summary>
public static class ResultUtils
{
    /// <summary>
    /// Вернуть результат обработки операций без возвращаемого значения или первую ошибку
    /// </summary>
    /// <param name="resultFunctions">функции возвращающие результат</param>
    /// <returns>результат выполнения операций</returns>
    public static Result GetResultOrFirstFailure(this List<Func<Result>> resultFunctions)
    {
        ArgumentNullException.ThrowIfNull(resultFunctions);

        foreach (var resultFunction in resultFunctions)
        {
            var result = resultFunction();
            if (result.IsFailure) return result;
        }

        return Result.Success();
    }
}
