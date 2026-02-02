using Microsoft.AspNetCore.Mvc;

public class ProductController : Controller
{


    MyContext _myContext;
    CartService _cartService;
    IWebHostEnvironment _env;
    private readonly ProductService productService;

    public ProductController(MyContext myContext, IWebHostEnvironment env, IConfiguration configuration
    , ProductService productService, CartService cartService)
    {
        _myContext = myContext;
        _env = env;
        this.productService = productService;
        _cartService = cartService;
    }

    public IActionResult Add()
    {
        var vm = new AddProductViewModel();
        vm.Categories = _myContext.ProductCategory.ToList();

        return View(vm);
    }

    [HttpPost]
    public async Task<IActionResult> Add(Product product)
    {

        Console.WriteLine("upload file : " + product.ProductImage.FileName + ":" + product.ProductImage.Length);


        var savePath = Path.Combine(_env.WebRootPath, "images");
        var fileName = Guid.NewGuid().ToString().Replace("-", "").Substring(0, 10) + ".jpg";

        Directory.CreateDirectory(savePath);
        var fullFileName = Path.Combine(savePath, fileName);

        //======== Save File ==============
        using (var ms = new MemoryStream())
        {
            product.ProductImage.CopyTo(ms);
            var bytes = ms.ToArray();

            //یکی از دو خط پایین
            await System.IO.File.WriteAllBytesAsync(fullFileName, bytes); //===> ذخیره روی دیسک و ذخیره نام آن در دیتابیس
            product.ImageBytes = bytes; //===> ذخیره کل فایل در دیتابیس
        }



        product.Image = fileName;
        productService.AddProduct(product);
        var rows = await _myContext.SaveChangesAsync();

        if (rows == 0)
        {
            var vm = new AddProductViewModel();
            vm.Categories = _myContext.ProductCategory.ToList();
            vm.Product = product;

            return View(vm);
        }

        return RedirectToAction("Index");
    }

    public async Task<IActionResult> Index(int page = 1)
    {
        var pageSize = 10;
        var products = await productService.GetProductsAsync(page, pageSize);
        return View(products);
    }


    public async Task<IActionResult> Edit(int id)
    {
        var product = await productService.GetProductById(id);

        var vm = new AddProductViewModel();
        vm.Categories = _myContext.ProductCategory.ToList();
        vm.Product = product;
        return View(vm);
    }


    [HttpPost]
    public async Task<IActionResult> Edit(Product product)
    {
        await productService.UpdateProduct(product);

        _myContext.SaveChanges();

        return RedirectToAction("Index");
    }


    public async Task<IActionResult> Delete(int id)
    {
        await productService.DeleteProduct(id);
        _myContext.SaveChanges();

        return RedirectToAction("Index");
    }

    public async Task<IActionResult> ShowFile(int id)
    {
        var product = await productService.GetProductById(id);

        return File(product.ImageBytes, "image/jpeg");
    }

    public async Task<IActionResult> List(int page = 1)
    {
        var products = await productService.GetProductsAsync(page, 30);

        return View(products);
    }

    public async Task<IActionResult> AddToCart(int id)
    {
        var product = await productService.GetProductById(id);

        int userId = 2;

        var cartItem = await _cartService.GetCartItemAsync(id, userId);
        if (cartItem == null)
        {
            cartItem = new CartItem()
            {
                Product = product,
                Quantity = 1,
                Price = product.Price,
                UserId = userId,
            };
            _cartService.AddCartItem(cartItem);

        }
        else
        {
            cartItem.Quantity++;
        }



        var rows = await _myContext.SaveChangesAsync();
        if (rows > 0)
            return RedirectToAction("list");
        return RedirectToAction("list");
    }

    public async Task<IActionResult> Clear()
    {
        var userId = 2;
        await _cartService.ClearCart3(userId);
        //await _myContext.SaveChangesAsync();

        return RedirectToAction("list");
    }
}