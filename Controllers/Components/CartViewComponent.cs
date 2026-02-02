using Microsoft.AspNetCore.Mvc;

public class CartViewComponent : ViewComponent
{
    CartService _cartService;

    public CartViewComponent(CartService cartService)
    {
        _cartService = cartService;
    }

    public async Task<IViewComponentResult> InvokeAsync()
    {
        var carts = await _cartService.GetCarts();
        return View("default",carts);
    }
}