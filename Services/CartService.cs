using Microsoft.EntityFrameworkCore;

public class CartService
{
    MyContext _myContext;

    public CartService(MyContext myContext)
    {
        _myContext = myContext;
    }


    public void AddCartItem(CartItem cart)
    {
        _myContext.CartItems.Add(cart);
    }

    public Task<List<CartItem>> GetCarts()
    {
        return _myContext
        .CartItems
        .AsNoTracking()
        .Include(x => x.Product)
            .ThenInclude(x => x.productCategory)
        .ToListAsync();

    }
    
    public async Task<CartItem> GetCartItemAsync(int productId,int userId)
    {
        var cartItem = await _myContext
        .CartItems
        .FirstOrDefaultAsync(x => x.ProductId == productId && x.UserId==userId);

        return cartItem;
    }

    public async Task<List<CartItem>> GetCartItemsAsync(int userId)
    {
        var cartItems = await _myContext
        .CartItems
        .Where(x => x.UserId == userId)
        .ToListAsync();

        return cartItems;
    }

    public async Task ClearCart(int userId)
    {
        var cartItems = await GetCartItemsAsync(userId);

        _myContext.CartItems.RemoveRange(cartItems);

    }

    public async Task ClearCart2(int userId)
    {
        await _myContext.Database
        .ExecuteSqlInterpolatedAsync($"delete from cartitems where userid={userId}");

    }

    public async Task ClearCart3(int userId)
    {
        await _myContext
        .CartItems
        .Where(x=>x.UserId==userId)
        .ExecuteDeleteAsync();

    }
}