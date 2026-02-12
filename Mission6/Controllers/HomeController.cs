using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Mission6.Models;

namespace Mission6.Controllers;

public class HomeController : Controller
{
    private readonly Mission6Context _context;

    public HomeController(Mission6Context context)
    {
        _context = context;
    }

    public IActionResult Index() => View();

    public IActionResult KnowJoel() => View();

    [HttpGet]
    public IActionResult MovieForm() => View();

    [HttpPost]
    public IActionResult MovieForm(Movie item)
    {
        if (ModelState.IsValid)
        {
            _context.Movie.Add(item);
            _context.SaveChanges();
            return RedirectToAction("Index");
        }

        return View(item);
    }
}