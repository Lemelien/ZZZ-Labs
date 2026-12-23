using Dapper;
using Microsoft.Data.Sqlite;
using Model;

namespace DataAccessLayer
{
    /// <summary>Универсальный репозиторий для работы с сущностями через Dapper.</summary>
    public class DapperRepository<T> : IRepository<T> where T : class, IDomainObject
    {
        private readonly string _connectionString;
        private readonly string _tableName;
        private readonly string _insertSql;
        private readonly string _updateSql;

        /// <summary>Принимает имя таблицы и список её изменяемых столбцов.</summary>
        /// <param name="tableName">Имя таблицы.</param>
        /// <param name="columns">Столбцы без первичного ключа Id.</param>
        public DapperRepository(string tableName, string[] columns)
        {
            _connectionString = Database.ConnectionString();
            _tableName = tableName;

            List<string> parameters = new List<string>();
            List<string> assignments = new List<string>();

            foreach (string column in columns)
            {
                parameters.Add("@" + column);
                assignments.Add(column + "=@" + column);
            }

            _insertSql = $"INSERT INTO {_tableName} ({string.Join(",", columns)}) VALUES ({string.Join(",", parameters)})";
            _updateSql = $"UPDATE {_tableName} SET {string.Join(",", assignments)} WHERE Id=@Id";
        }

        /// <summary>Добавляет сущность и присваивает ей идентификатор из базы данных.</summary>
        public void Add(T item)
        {
            using (SqliteConnection db = new SqliteConnection(_connectionString))
            {
                db.Open();
                db.Execute(_insertSql, item);
                item.Id = db.QuerySingle<int>("SELECT last_insert_rowid()");
            }
        }

        /// <summary>Удаляет сущность по идентификатору.</summary>
        public void Delete(int id)
        {
            using (SqliteConnection db = new SqliteConnection(_connectionString))
            {
                db.Execute($"DELETE FROM {_tableName} WHERE Id=@id", new { id });
            }
        }

        /// <summary>Возвращает все сущности из таблицы.</summary>
        public List<T> ReadAll()
        {
            using (SqliteConnection db = new SqliteConnection(_connectionString))
            {
                return new List<T>(db.Query<T>($"SELECT * FROM {_tableName} ORDER BY Id"));
            }
        }

        /// <summary>Получает сущность по идентификатору или null, если её нет.</summary>
        public T? ReadById(int id)
        {
            using (SqliteConnection db = new SqliteConnection(_connectionString))
            {
                return db.QuerySingleOrDefault<T>($"SELECT * FROM {_tableName} WHERE Id=@id", new { id });
            }
        }

        /// <summary>Обновляет данные существующей сущности.</summary>
        public void Update(T item)
        {
            using (SqliteConnection db = new SqliteConnection(_connectionString))
            {
                db.Execute(_updateSql, item);
            }
        }
    }
}
