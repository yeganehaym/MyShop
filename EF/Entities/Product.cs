using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

public class Product : BaseEntity
{

    [StringLength(100)]
    public string Name { get; set; }
    public decimal Price { get; set; }

    public int Quantity { get; set; }

    public string Description { get; set; }

    public string Image { get; set; }

    public byte[] ImageBytes{ get; set; }

    [NotMapped]
    public IFormFile ProductImage { get; set; }


    public ProductCategory productCategory { get; set; }
    public int productCategoryId { get; set; }

}
