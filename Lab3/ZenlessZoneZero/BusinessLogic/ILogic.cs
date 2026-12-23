using Model;
namespace BusinessLogic;
public interface ILogic
{
    void Add(Agent agent);
    void Delete(int id);
    List<Agent> ReadAll();
    Agent? ReadById(int id);
    void Update(Agent agent);
    List<Agent> FilterByFaction(string faction);
    Dictionary<string, int> GroupByAttribute();
}
