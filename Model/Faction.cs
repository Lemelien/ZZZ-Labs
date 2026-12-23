namespace Model
{
    /// <summary>Сущность фракции из справочника ZZZ.</summary>
    public class Faction : IDomainObject
    {
        public int Id { get; set; }
        public string Name { get; set; } = "";
        public string Description { get; set; } = "";
    }
}
