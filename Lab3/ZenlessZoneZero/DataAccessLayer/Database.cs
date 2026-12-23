using Dapper;
using Microsoft.Data.Sqlite;
using Model;

namespace DataAccessLayer
{
    /// <summary>Настраивает и инициализирует базу данных ZZZ.</summary>
    public static class Database
    {
        public const string AgentTable = "Agents";
        public const string FactionTable = "Factions";

        public static readonly string[] AgentColumns =
        {
            "Name", "Faction", "Attribute", "Specialty", "Rank", "ImageFile"
        };

        public static readonly string[] FactionColumns =
        {
            "Name", "Description"
        };

        /// <summary>Возвращает строку подключения к базе с двумя сущностями.</summary>
        public static string ConnectionString()
        {
            string folder = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "ZZZAgentArchive");
            Directory.CreateDirectory(folder);
            return new SqliteConnectionStringBuilder
            {
                DataSource = Path.Combine(folder, "agents_factions.db")
            }.ToString();
        }

        /// <summary>Создаёт и заполняет обе таблицы через Entity Framework.</summary>
        public static void InitializeEf()
        {
            using (DBContext context = new DBContext())
            {
                if (context.Database.EnsureCreated())
                {
                    context.Agents.AddRange(Seed.Create());
                    context.Factions.AddRange(Seed.CreateFactions());
                    context.SaveChanges();
                }
            }
        }

        /// <summary>Создаёт и заполняет обе таблицы через Dapper.</summary>
        public static void InitializeDapper(string connection)
        {
            using (SqliteConnection db = new SqliteConnection(connection))
            {
                db.Open();
                using (SqliteTransaction transaction = db.BeginTransaction())
                {
                    if (db.ExecuteScalar<long>("SELECT COUNT(*) FROM sqlite_master WHERE type='table' AND name='Agents'", transaction: transaction) == 0)
                    {
                        db.Execute("CREATE TABLE Agents (Id INTEGER PRIMARY KEY AUTOINCREMENT, Name TEXT NOT NULL, Faction TEXT NOT NULL, Attribute TEXT NOT NULL, Specialty TEXT NOT NULL, Rank TEXT NOT NULL, ImageFile TEXT NOT NULL)", transaction: transaction);
                        db.Execute("INSERT INTO Agents (Id,Name,Faction,Attribute,Specialty,Rank,ImageFile) VALUES (@Id,@Name,@Faction,@Attribute,@Specialty,@Rank,@ImageFile)", Seed.Create(), transaction);
                    }

                    if (db.ExecuteScalar<long>("SELECT COUNT(*) FROM sqlite_master WHERE type='table' AND name='Factions'", transaction: transaction) == 0)
                    {
                        db.Execute("CREATE TABLE Factions (Id INTEGER PRIMARY KEY AUTOINCREMENT, Name TEXT NOT NULL, Description TEXT NOT NULL)", transaction: transaction);
                        db.Execute("INSERT INTO Factions (Id,Name,Description) VALUES (@Id,@Name,@Description)", Seed.CreateFactions(), transaction);
                    }

                    transaction.Commit();
                }
            }
        }
    }
}
