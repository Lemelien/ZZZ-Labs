using DataAccessLayer;
using Model;
using Ninject.Modules;

namespace BusinessLogic
{
    /// <summary>Регистрирует зависимости для двух сущностей приложения.</summary>
    public class SimpleConfigModule : NinjectModule
    {
        private bool _isEntityFramework = true;

        public override void Load()
        {
            if (_isEntityFramework)
            {
                Database.InitializeEf();
                Bind<IRepository<Agent>>().To<EntityRepository<Agent>>().InSingletonScope();
                Bind<IRepository<Faction>>().To<EntityRepository<Faction>>().InSingletonScope();
            }
            else
            {
                Database.InitializeDapper(Database.ConnectionString());
                Bind<IRepository<Agent>>().To<DapperRepository<Agent>>()
                    .InSingletonScope()
                    .WithConstructorArgument("tableName", Database.AgentTable)
                    .WithConstructorArgument("columns", Database.AgentColumns);
                Bind<IRepository<Faction>>().To<DapperRepository<Faction>>()
                    .InSingletonScope()
                    .WithConstructorArgument("tableName", Database.FactionTable)
                    .WithConstructorArgument("columns", Database.FactionColumns);
            }

            Bind<AgentStatisticsService>().ToSelf();
            Bind<ILogic>().To<Logic>();
            Bind<IFactionLogic>().To<FactionLogic>();
        }
    }
}
