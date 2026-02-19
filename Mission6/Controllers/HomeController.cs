using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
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
    public IActionResult MovieForm()
    {
        ViewBag.Categories = _context.Categories
            .OrderBy(x => x.CategoryName)
            .ToList();
        
        return View("MovieForm", new Movie());
    }

    [HttpPost]
    public IActionResult MovieForm(Movie item)
    {
        if (ModelState.IsValid)
        {
            _context.Movies.Add(item);
            _context.SaveChanges();
            return RedirectToAction("Index");
        }
        else // Validation failed
        {
            ViewBag.Categories = _context.Categories
                .OrderBy(x => x.CategoryName)
                .ToList();
            return View(item);
        }
    }

    public IActionResult MovieList()
    {
        // Linq
        var movielist = _context.Movies
            .Include(x => x.Category)
            .OrderBy(x => x.MovieId)
            .ToList();
        return View(movielist);
    }

    [HttpGet]
    public IActionResult Edit(int id)
    {
        var movie = _context.Movies
            .Single(x => x.MovieId == id);
        
        ViewBag.Categories = _context.Categories
            .OrderBy(x => x.CategoryName)
            .ToList();
        
        return View("MovieForm", movie);
    }
    
    [HttpPost]
    public IActionResult Edit(Movie updatedMovie)
    {
        if (ModelState.IsValid)
        {
            _context.Movies.Update(updatedMovie);
            _context.SaveChanges();
            return RedirectToAction("MovieList");
        }

        ViewBag.Categories = _context.Categories
            .OrderBy(x => x.CategoryName)
            .ToList();

        return View("MovieForm", updatedMovie);
    }


    [HttpGet]
    public IActionResult Delete(int id)
    {
        var movieToDelete = _context.Movies
            .Single(x => x.MovieId == id);
        
        return View(movieToDelete);
    }

    [HttpPost]
    public IActionResult Delete(Movie movieToDelete)
    {
        _context.Movies.Remove(movieToDelete);
        _context.SaveChanges();
        return RedirectToAction("MovieList");
    }
}