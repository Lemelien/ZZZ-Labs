using Model;

namespace BusinessLogic
{
    public class Logic : ILogic
    {
        private readonly List<Agent> _agents = Seed.Create();
        private int _nextId = 7;

        public void Add(Agent agent)
        {
            Validate(agent);
            Agent newAgent = Copy(agent);
            newAgent.Id = _nextId;
            _nextId++;
            _agents.Add(newAgent);
        }

        public void Delete(int id)
        {
            foreach (Agent agent in _agents)
            {
                if (agent.Id == id)
                {
                    _agents.Remove(agent);
                    return;
                }
            }
        }

        public List<Agent> ReadAll()
        {
            List<Agent> result = new List<Agent>();
            foreach (Agent agent in _agents)
                result.Add(Copy(agent));
            return result;
        }

        public Agent? ReadById(int id)
        {
            foreach (Agent agent in _agents)
            {
                if (agent.Id == id)
                    return Copy(agent);
            }
            return null;
        }

        public void Update(Agent agent)
        {
            Validate(agent);
            for (int i = 0; i < _agents.Count; i++)
            {
                if (_agents[i].Id == agent.Id)
                {
                    _agents[i] = Copy(agent);
                    return;
                }
            }
            throw new ArgumentException("Агент не найден.");
        }

        public List<Agent> FilterByFaction(string faction)
        {
            List<Agent> result = new List<Agent>();
            foreach (Agent agent in ReadAll())
            {
                if (agent.Faction.Contains(faction.Trim(), StringComparison.OrdinalIgnoreCase))
                    result.Add(agent);
            }
            return result;
        }

        public Dictionary<string, int> GroupByAttribute()
        {
            Dictionary<string, int> result = new Dictionary<string, int>();
            foreach (Agent agent in ReadAll())
            {
                if (result.ContainsKey(agent.Attribute))
                    result[agent.Attribute]++;
                else
                    result.Add(agent.Attribute, 1);
            }
            return result;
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
