using Domain.Entities;

namespace Domain.Repositories;

/// <summary>
/// Интерфейс репозитория для агрегатов
/// </summary>
/// <typeparam name="TKey">тип ключа агрегата</typeparam>
/// <typeparam name="TAggregate">тип агрегата, или интерфейса</typeparam>
public interface IRepository<TKey, TAggregate> where TKey : IIdentity
{
    /// <summary>
    /// Сгенерировать новый <see cref="TKey"/>
    /// </summary>
    /// <returns>Ключ</returns>
    public TKey GetNextId();
    
    /// <summary>
    /// Получить <see cref="TAggregate"/> по <see cref="TKey"/>
    /// </summary>
    /// <param name="id">ключ</param>
    /// <returns>агрегат или ошибка если item не найден</returns>
    public TAggregate GetById(TKey id);

    /// <summary>
    /// Получить <see cref="TAggregate"/> по <see cref="TKey"/>
    /// </summary>
    /// <param name="id">ключ</param>
    /// <returns>агрегат или null</returns>
    public TAggregate? FindById(TKey id);
    
    /// <summary>
    /// Извлечь список <see cref="TAggregate"/> по списку <see cref="TKey"/>
    /// </summary>
    /// <param name="ids">список ключей</param>
    /// <returns>список сущностей</returns>
    public IEnumerable<TAggregate> GetAllById(IEnumerable<TKey> ids);

    /// <summary>
    /// Добавление нового объекта <see cref="TAggregate"/>
    /// </summary>
    /// <param name="aggregate">агрегат или агрегат, реализующий интерфейс</param>
    public void Add(TAggregate aggregate);

    /// <summary>
    /// Удаление объекта <see cref="TAggregate"/>
    /// </summary>
    /// <param name="aggregate">агрегат или агрегат, реализующий интерфейс</param>
    public void Delete(TAggregate aggregate);

    /// <summary>
    /// Сохранение изменений <see cref="TAggregate"/>
    /// </summary>
    /// <param name="aggregate">агрегат или агрегат, реализующий интерфейс</param>
    public void Save(TAggregate aggregate);
}