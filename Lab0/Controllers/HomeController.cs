using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Lab0.Models;

namespace Lab0.Controllers;

public class HomeController : Controller
{
    private readonly ILogger<HomeController> _logger;
    private int _counter = 0;

    public HomeController(ILogger<HomeController> logger)
    {
        _logger = logger;
    }

    public IActionResult Index()
    {
        return View();
    }

    public IActionResult Privacy()
    {
        return View();
    }

    public IActionResult About()
    {
        return View();

    }

    public IActionResult age(DateTime date)
    {
        ViewBag.Age = DateTime.Year - date.Now.Year;
        return View();
    }

    public IActionResult Calc(double? x , double? y,[FromQuery(Name="operator")]string op)
    {
        if (x is null || y is null)
        {
 
            return View("CalculatorError","brak wartosci x lub y");
        }
        switch (op)
        {
            case "add":
                ViewBag.Result = $"{x} + {y} =  {x + y}";
               
                break;
            case"sub":
                ViewBag.Result = $"{x} - {y} =  {x - y}";
                break;
            case"mul":
                ViewBag.Result = $"{x} * {y} =  {x * y}";
                break;
            default:
                ViewBag.result = "Nieznany operator";
                break;
        }

        if (ViewBag.result == "brak wartosci x lub y")
        {
            
        }
       
        
        return View();
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}