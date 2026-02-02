public class CartItem : BaseEntity
{
    public Product Product { get; set; }
    public int ProductId { get; set; }

    public User User { get; set; }
    public int UserId { get; set; }

    public decimal Price { get; set; }
    
    public int Quantity { get; set; }

    public decimal FinalPrice => Price * Quantity;

}