
using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SakeenahWeb.Models;
using SakeenahWeb.Data;

namespace SakeenahWeb.Controllers;

public class HomeController : Controller
{
    private readonly ILogger<HomeController> _logger;
    private readonly ApplicationDbContext _context;

    public HomeController(ILogger<HomeController> logger,
                          ApplicationDbContext context)
    {
        _logger = logger;
        _context = context;
    }

    public async Task<IActionResult> Index()
    {
        // Read language cookie
        ViewData["Language"] = Request.Cookies["Language"] ?? "en";

        // Retrieve selected emotion from session
        string? emotion = HttpContext.Session.GetString("SelectedEmotion");

        ViewData["SelectedEmotion"] = emotion;

        // Retrieve duas from database
        var query = _context.Set<Dua>().AsQueryable();

        // Search duas by selected emotion
        if (!string.IsNullOrEmpty(emotion))
        {
            query = query.Where(d => d.Emotion.ToLower() == emotion);
        }

        ViewData["Duas"] = await query.ToListAsync();

        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult SetLanguage(string language)
    {
        if (language != "en" && language != "ar")
        {
            return BadRequest("Invalid language");
        }

        CookieOptions options = new CookieOptions();
        options.Expires = DateTime.Now.AddDays(30);
        options.HttpOnly = true;
        options.IsEssential = true;

        Response.Cookies.Append("Language", language, options);

        return RedirectToAction("Index");
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult SelectEmotion(string emotion)
    {
        if (emotion != "sad" && emotion != "anxious" &&
            emotion != "grateful" && emotion != "happy")
        {
            return BadRequest("Invalid emotion");
        }

        HttpContext.Session.SetString("SelectedEmotion", emotion);

        return RedirectToAction("Index");
    }

    public IActionResult About()
    {
        return View();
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
