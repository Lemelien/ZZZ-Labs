using Model;

namespace BusinessLogic
{
    /// <summary>Интерфейс бизнес-логики справочника фракций.</summary>
    public interface IFactionLogic
    {
        void Add(Faction faction);
        void Delete(int id);
        List<Faction> ReadAll();
        Faction? ReadById(int id);
        void Update(Faction faction);
    }
}
