namespace Model;
/// <summary>Сущность игрового агента, хранимая в базе данных.</summary>
public class Agent : IDomainObject
{
    /// <summary>Уникальный идентификатор агента.</summary>
    public int Id { get; set; }
    /// <summary>Имя агента.</summary>
    public string Name { get; set; } = "";
    /// <summary>Фракция агента.</summary>
    public string Faction { get; set; } = "";
    /// <summary>Боевой атрибут агента.</summary>
    public string Attribute { get; set; } = "";
    /// <summary>Специализация агента.</summary>
    public string Specialty { get; set; } = "";
    /// <summary>Ранг агента.</summary>
    public string Rank { get; set; } = "A";
    /// <summary>Имя файла или путь к изображению.</summary>
    public string ImageFile { get; set; } = "";
}
