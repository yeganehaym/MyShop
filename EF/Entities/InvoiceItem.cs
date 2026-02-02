public class InvoiceItem : BaseEntity
{
    public Product Product { get; set; }
    public int ProductId { get; set; }

    public Invoice Invoice { get; set; }
    public int InvoiceId { get; set; }

    public decimal Price { get; set; }

    public int Quantity { get; set; }

    public decimal FinalPrice => Price * Quantity;
}