public class BaseEntity
{
    
    public int Id { get; set; }
    public bool IsRemoved { get; set; }

    public DateTime CreationDate { get; set; } = DateTime.Now;
    public DateTime? LastUpdateDate { get; set; }

    public int Version { get; set; }
}