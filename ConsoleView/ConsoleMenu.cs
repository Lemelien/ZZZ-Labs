using BusinessLogic;
using Model;
namespace ConsoleView;
public class ConsoleMenu
{
    private readonly ILogic logic;
    private readonly IFactionLogic factionLogic;

    public ConsoleMenu(ILogic logic, IFactionLogic factionLogic)
    {
        this.logic = logic;
        this.factionLogic = factionLogic;
    }
    public void Run()
    {
        while (true)
        {
            Console.WriteLine("\nZZZ / 1 Список | 2 Добавить | 3 Изменить | 4 Удалить | 5 Найти | 6 Фракция | 7 Атрибуты | 8 Справочник фракций | 0 Выход");
            try
            {
                switch (Console.ReadLine())
                {
                    case "1": Show(logic.ReadAll()); break;
                    case "2": logic.Add(Input()); break;
                    case "3": var id = ReadId(); var a = Input(); a.Id = id; logic.Update(a); break;
                    case "4": logic.Delete(ReadId()); break;
                    case "5": var found = logic.ReadById(ReadId()); if (found != null) Show(new[] { found }); else Console.WriteLine("Не найден"); break;
                    case "6": Show(logic.FilterByFaction(Ask("Фракция"))); break;
                    case "7": foreach (var g in logic.GroupByAttribute()) Console.WriteLine($"{g.Key}: {g.Value}"); break;
                    case "8": new FactionMenu(factionLogic).Run(); break;
                    case "0": case null: return;
                }
            }
            catch (Exception e) { Console.WriteLine(e.Message); }
        }
    }
    private static int ReadId() => int.Parse(Ask("ID"));
    private static string Ask(string title) { Console.Write(title + ": "); return Console.ReadLine() ?? ""; }
    private static Agent Input() => new() { Name = Ask("Имя"), Faction = Ask("Фракция"), Attribute = Ask("Атрибут"), Specialty = Ask("Специализация"), Rank = Ask("Ранг A/S"), ImageFile = Ask("Имя картинки") };
    private static void Show(IEnumerable<Agent> agents)
    {
        foreach (var a in agents) Console.WriteLine($"{a.Id} | {a.Name} | {a.Faction} | {a.Attribute} | {a.Specialty} | {a.Rank}");
    }
}
