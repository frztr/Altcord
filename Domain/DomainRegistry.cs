using Microsoft.Extensions.DependencyInjection;

namespace Domain;

/// <summary>
/// Статический класс для предоставления доступа к глобальным объектам.
/// </summary>
public static class DomainRegistry
{
    /// <summary>
    /// Провайдер сервисов DI
    /// </summary>
    public static IServiceProvider Provider { get; set; } = new ServiceCollection().BuildServiceProvider();
}
