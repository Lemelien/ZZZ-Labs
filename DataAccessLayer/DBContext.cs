using Microsoft.EntityFrameworkCore;
using Model;

namespace DataAccessLayer
{
    /// <summary>Контекст базы данных для агентов и фракций.</summary>
    public class DBContext : DbContext
    {
        public DbSet<Agent> Agents { get; set; }
        public DbSet<Faction> Factions { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder options)
        {
            options.UseSqlite(DataAccessLayer.Database.ConnectionString());
        }
    }
}
