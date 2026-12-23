using BusinessLogic;
using Model;

namespace ConsoleView
{
    /// <summary>Консольное меню для управления фракциями.</summary>
    public class FactionMenu
    {
        private readonly IFactionLogic _logic;

        public FactionMenu(IFactionLogic logic)
        {
            _logic = logic;
        }

        public void Run()
        {
            while (true)
            {
                Console.WriteLine("\nФРАКЦИИ / 1 Список | 2 Добавить | 3 Изменить | 4 Удалить | 5 Найти | 0 Назад");
                try
                {
                    switch (Console.ReadLine())
                    {
                        case "1":
                            foreach (Faction faction in _logic.ReadAll())
                                Show(faction);
                            break;
                        case "2":
                            _logic.Add(Input());
                            Console.WriteLine("Фракция добавлена.");
                            break;
                        case "3":
                            int id = ReadId();
                            Faction changed = Input();
                            changed.Id = id;
                            _logic.Update(changed);
                            Console.WriteLine("Фракция изменена.");
                            break;
                        case "4":
                            _logic.Delete(ReadId());
                            Console.WriteLine("Фракция удалена.");
                            break;
                        case "5":
                            Faction? found = _logic.ReadById(ReadId());
                            if (found != null)
                                Show(found);
                            else
                                Console.WriteLine("Не найдена.");
                            break;
                        case "0":
                        case null:
                            return;
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine(ex.Message);
                }
            }
        }

        private int ReadId()
        {
            Console.Write("ID: ");
            return int.Parse(Console.ReadLine() ?? "");
        }

        private Faction Input()
        {
            Console.Write("Название: ");
            string name = Console.ReadLine() ?? "";
            Console.Write("Описание: ");
            string description = Console.ReadLine() ?? "";
            return new Faction { Name = name, Description = description };
        }

        private void Show(Faction faction)
        {
            Console.WriteLine($"{faction.Id} | {faction.Name} | {faction.Description}");
        }
    }
}
