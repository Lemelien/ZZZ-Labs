using DataAccessLayer;
using Model;

namespace BusinessLogic
{
    /// <summary>Выполняет CRUD-операции со справочником фракций.</summary>
    public class FactionLogic : IFactionLogic
    {
        private readonly IRepository<Faction> _repository;

        public FactionLogic(IRepository<Faction> repository)
        {
            _repository = repository;
        }

        /// <summary>Проверяет и добавляет новую фракцию.</summary>
        public void Add(Faction faction)
        {
            faction.Id = 0;
            Validate(faction);
            _repository.Add(faction);
        }

        /// <summary>Удаляет фракцию по идентификатору.</summary>
        public void Delete(int id)
        {
            if (_repository.ReadById(id) == null)
                throw new ArgumentException("Фракция не найдена.");
            _repository.Delete(id);
        }

        /// <summary>Возвращает список фракций.</summary>
        public List<Faction> ReadAll()
        {
            return _repository.ReadAll();
        }

        /// <summary>Возвращает фракцию по идентификатору.</summary>
        public Faction? ReadById(int id)
        {
            return _repository.ReadById(id);
        }

        /// <summary>Проверяет и сохраняет изменения фракции.</summary>
        public void Update(Faction faction)
        {
            if (_repository.ReadById(faction.Id) == null)
                throw new ArgumentException("Фракция не найдена.");
            Validate(faction);
            _repository.Update(faction);
        }

        private void Validate(Faction faction)
        {
            faction.Name = faction.Name.Trim();
            faction.Description = faction.Description.Trim();
            if (string.IsNullOrWhiteSpace(faction.Name))
                throw new ArgumentException("Введите название фракции.");

            foreach (Faction item in _repository.ReadAll())
            {
                if (item.Id != faction.Id && item.Name.Equals(faction.Name, StringComparison.OrdinalIgnoreCase))
                    throw new ArgumentException("Фракция с таким названием уже есть.");
            }
        }
    }
}
