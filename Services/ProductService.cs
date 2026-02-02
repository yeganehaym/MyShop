using Microsoft.EntityFrameworkCore;

public class ProductService
{
    private readonly MyContext _myContext;

    public ProductService(MyContext myContext)
    {
        _myContext = myContext;
    }

    public void AddProduct(Product product)
    {

        _myContext.Products.Add(product);
    }

    public async Task<List<Product>> GetProductsAsync(int page, int pageSize)
    {
        var skip = (page - 1) * pageSize;

        return await _myContext.Products
            .AsNoTracking()
            .OrderByDescending(x => x.Price)
            .Skip(skip)
            .Take(pageSize)
            .ToListAsync();
    }

    

    public async Task<Product> GetProductById(int id)
    {
        return await _myContext.Products.FindAsync(id);
    }

    public async Task UpdateProduct(Product product)
    {
        var dbProduct =await GetProductById(product.Id);

        dbProduct.Name = product.Name;
        dbProduct.Price = product.Price;
        dbProduct.LastUpdateDate = DateTime.Now;

    }

    public async Task DeleteProduct(int id)
    {
        var dbProduct =await GetProductById(id);

        _myContext.Products.Remove(dbProduct);
     
    }
}