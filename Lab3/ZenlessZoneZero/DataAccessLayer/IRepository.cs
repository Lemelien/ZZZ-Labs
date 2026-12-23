using Model;

namespace DataAccessLayer
{
    /// <summary>Общий интерфейс CRUD-операций для сущностей модели.</summary>
    public interface IRepository<T> where T : IDomainObject
    {
        /// <summary>Добавляет новую сущность.</summary>
        /// <param name="item">Добавляемый объект.</param>
        void Add(T item);

        /// <summary>Удаляет сущность по идентификатору.</summary>
        /// <param name="id">Идентификатор удаляемого объекта.</param>
        void Delete(int id);

        /// <summary>Возвращает список всех сущностей.</summary>
        List<T> ReadAll();

        /// <summary>Возвращает объект по идентификатору или null.</summary>
        /// <param name="id">Идентификатор искомого объекта.</param>
        T? ReadById(int id);

        /// <summary>Обновляет данные существующей сущности.</summary>
        /// <param name="item">Объект с изменёнными данными.</param>
        void Update(T item);
    }
}
