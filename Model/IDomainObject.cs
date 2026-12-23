namespace Model;

/// <summary>Общий интерфейс сущностей, содержащий идентификатор.</summary>
public interface IDomainObject
{
    /// <summary>Уникальный идентификатор сущности.</summary>
    int Id { get; set; }
}
