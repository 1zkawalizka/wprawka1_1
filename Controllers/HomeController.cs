using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using wprawka1_1.Models;
using wprawka1_1.Data;

namespace wprawka1_1.Controllers;

public class HomeController : Controller
{
    private readonly Db _context;

    public HomeController(Db context)
    {
        _context = context;
    }

    public IActionResult Index()
    {
        var eventsList = _context.Event.ToList();   // pobieramy dane z bazy
        return View(eventsList);                    // wysyłamy do Index.cshtml
    }

    public IActionResult Privacy()
    {
        return View();
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel
        {
            RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier
        });
    }
}