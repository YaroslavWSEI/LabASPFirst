using Lab0.Models;
using Microsoft.AspNetCore.Mvc;

namespace Lab0.Controllers;

public class ContactController : Controller
{
    // GET
    private static Dictionary<int, Contact> _contacts = new ()
    {
        {1,new Contact()
            {
                Id=1,
                Name="Husen",
                Email="Husein@gmail.com",
                BirthDate = DateOnly.FromDateTime(new DateTime(1990,1,1)),
            }
        }
    };
    private int i = 0;
    public IActionResult Index()
    {
        return View(_contacts.Values.ToList
            ());
    }
    [HttpGet]
    public IActionResult Create()
    {
        return View();
    }
    [HttpPost]
    public IActionResult Create(Contact contact)
    {
        if (ModelState.IsValid)
        {
            contact.Id = ++i;
            _contacts.Add(contact.Id,contact);
            return RedirectToAction("Index");
        }
        return View(contact);
    }

    public IActionResult Details(int id)
    {
        if (_contacts.ContainsKey(id))
        {
            return View(_contacts[id]);
        }
        else
        {
            return NotFound();
        }
    }
}