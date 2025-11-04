using Lab0.Models;
using Microsoft.AspNetCore.Mvc;

namespace Lab0.Controllers;

public class OrganizationController(AddDbContext context) : Controller
{
    // GET
    public IActionResult Index()
    {
        return View(context.Organizations.toList());
    }
    [HttpGet]
    pulibc IActionResult AddContacts
}