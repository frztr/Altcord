namespace Domain.Utils;

/// <summary>
/// Вспомогательный класс для работы со строками
/// </summary>
public static class StringUtils
{
    /// <summary>
    /// Начать строку с заглавной буквы
    /// </summary>
    /// <param name="str">входная строка</param>
    /// <returns>строка, начинающаяся с заглавной буквы</returns>
    public static string BeginWithUpperCase(this string str)
    {
        if (string.IsNullOrEmpty(str))
            return "";
        return $"{str.Substring(0, 1).ToUpper()}{str.Substring(1, str.Length - 1)}";
    }

    /// <summary>
    /// Начать строку с строчной буквы
    /// </summary>
    /// <param name="str">входная строка</param>
    /// <returns>строка, начинающаяся с строчной буквы</returns>
    public static string BeginWithLowerCase(this string str)
    {
        if (string.IsNullOrEmpty(str))
            return "";
        return $"{str.Substring(0, 1).ToLower()}{str.Substring(1, str.Length - 1)}";
    }
}
