public class Invoice : BaseEntity
{
    public User User { get; set; }
    public int UserId { get; set; }

    public InvoiceStatus Status{ get; set; }
    public List<InvoiceItem> Items { get; set; }


}
