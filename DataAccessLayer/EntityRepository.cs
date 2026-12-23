using Microsoft.EntityFrameworkCore;
using Model;

namespace DataAccessLayer
{
    /// <summary>Универсальный репозиторий для работы с сущностями через Entity Framework.</summary>
    public class EntityRepository<T> : IRepository<T> where T : class, IDomainObject, new()
    {
        /// <summary>Добавляет новую сущность в базу данных.</summary>
        public void Add(T item)
        {
            using (DBContext context = new DBContext())
            {
                context.Set<T>().Add(item);
                context.SaveChanges();
            }
        }

        /// <summary>Удаляет сущность по идентификатору.</summary>
        public void Delete(int id)
        {
            using (DBContext context = new DBContext())
            {
                T? item = context.Set<T>().Find(id);
                if (item != null)
                {
                    context.Set<T>().Remove(item);
                    context.SaveChanges();
                }
            }
        }

        /// <summary>Получает список всех сущностей.</summary>
        public List<T> ReadAll()
        {
            using (DBContext context = new DBContext())
            {
                return new List<T>(context.Set<T>());
            }
        }

        /// <summary>Находит сущность по идентификатору или возвращает null.</summary>
        public T? ReadById(int id)
        {
            using (DBContext context = new DBContext())
            {
                return context.Set<T>().Find(id);
            }
        }

        /// <summary>Сохраняет изменения сущности.</summary>
        public void Update(T item)
        {
            using (DBContext context = new DBContext())
            {
                context.Entry(item).State = EntityState.Modified;
                context.SaveChanges();
            }
        }
    }
}
