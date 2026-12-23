using Model;
using DataAccessLayer;

namespace BusinessLogic
{
    public class Logic : ILogic
    {
        private readonly IRepository<Agent> _repository;

        private readonly AgentStatisticsService _statisticsService;

        public Logic(IRepository<Agent> repository, AgentStatisticsService statisticsService)
        {
            _repository = repository;
            _statisticsService = statisticsService;
        }

        public void Add(Agent agent)
        {
            Validate(agent);
            Agent newAgent = Copy(agent);
            newAgent.Id = 0;
            _repository.Add(newAgent);
        }

        public void Delete(int id)
        {
            _repository.Delete(id);
        }

        public List<Agent> ReadAll()
        {
            return _repository.ReadAll();
        }

        public Agent? ReadById(int id)
        {
            return _repository.ReadById(id);
        }

        public void Update(Agent agent)
        {
            Validate(agent);
            if (_repository.ReadById(agent.Id) == null)
                throw new ArgumentException("Агент не найден.");
            _repository.Update(Copy(agent));
        }

        public List<Agent> FilterByFaction(string faction)
        {
            return _statisticsService.FilterByFaction(faction);
        }

        public Dictionary<string, int> GroupByAttribute()
        {
            return _statisticsService.GroupByAttribute();
        }

        private void Validate(Agent agent)
        {
            if (string.IsNullOrWhiteSpace(agent.Name) || string.IsNullOrWhiteSpace(agent.Faction) ||
                string.IsNullOrWhiteSpace(agent.Attribute) || string.IsNullOrWhiteSpace(agent.Specialty))
                throw new ArgumentException("Заполните имя, фракцию, атрибут и специализацию.");
            if (agent.Rank != "A" && agent.Rank != "S")
                throw new ArgumentException("Ранг должен быть A или S.");
        }

        private Agent Copy(Agent agent)
        {
            return new Agent
            {
                Id = agent.Id,
                Name = agent.Name,
                Faction = agent.Faction,
                Attribute = agent.Attribute,
                Specialty = agent.Specialty,
                Rank = agent.Rank,
                ImageFile = agent.ImageFile
            };
        }
    }
}
