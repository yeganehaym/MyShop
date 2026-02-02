using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Database.Models;
using Microsoft.EntityFrameworkCore;
using Database.Servives;

namespace Database.Controllers;

public class HomeController : Controller
{

    MyContext _myContext;
    IWebHostEnvironment _env;
    IConfiguration _configuration;
    MathService _mathService;
    private readonly ISmsManager smsManager;
    private readonly ProductService productService;

    public HomeController(MyContext myContext,IWebHostEnvironment env,IConfiguration configuration
    ,MathService mathService,[FromKeyedServices("tuba")]ISmsManager smsManager,ProductService productService)
    {
        _myContext = myContext;
        _env = env;
        _configuration = configuration;
        _mathService = mathService;
        this.smsManager = smsManager;
        this.productService = productService;
    }
   


    public IActionResult PathAction()
    {
        return Content($"ContentRootPath={_env.ContentRootPath} + WebRootPath={_env.WebRootPath} - ConnectionString={_configuration["ConnectionStrings:default"]}");
    }

    public IActionResult TestClass()
    {

        var result = _mathService.Sum(2, 5);
        return Content(result.ToString());
    }

    public IActionResult TestSms()
    {
        smsManager.SendSms("09120000000", "Hello from our system");
        var credit = smsManager.GetCredit();
        return Content($"Sms sent successfully. Your credit is {credit}");
    }

    public IActionResult Upload()
    {
        return View();
    }

    [HttpPost]
    public IActionResult Upload(IFormFile file)
    {
        var savePath = Path.Combine(_env.ContentRootPath, "images");
        var fileName = Guid.NewGuid().ToString().Replace("-", "").Substring(0, 10) + ".jpg";

        Directory.CreateDirectory(savePath);
        var fullFileName = Path.Combine(savePath, fileName);

        //======== Save File ==============
        using (var ms = new MemoryStream())
        {
            file.CopyTo(ms);
            var bytes = ms.ToArray();
            System.IO.File.WriteAllBytes(fullFileName, bytes);
        }

        return View();
    }

    public IActionResult Download(string id)
    {
        var path = Path.Combine(_env.ContentRootPath, "images", id);

        if (System.IO.File.Exists(path) == false)
            return Content("File Not Found");

        return PhysicalFile(path, "image/jpeg");
    }

    public IActionResult Download2(string id)
    {
        var path = Path.Combine(_env.ContentRootPath, "images", id);

        if (System.IO.File.Exists(path) == false)
            return Content("File Not Found");

        return PhysicalFile(path, "image/jpeg", "ok.jpg");
    }

}
