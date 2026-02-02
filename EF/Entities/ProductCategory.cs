using System.ComponentModel.DataAnnotations;

public class ProductCategory : BaseEntity
{
     [StringLength(100)]
    public string Name { get; set; }

    public List<Product> Products { get; set; }
}