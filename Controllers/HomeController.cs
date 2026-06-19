using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using VotingSystem.Models;

namespace VotingSystem.Controllers;

public class HomeController : Controller
{
    public IActionResult Index()
    {
        return View();
    }

    public IActionResult About()
    {
        var developers = new List<DeveloperInfo>
        {
            new() { FullName = "Неграш Никита", Role = "Fullstack-разработчик", Description = "Разработка архитектуры приложения, серверной логики и пользовательского интерфейса" },
            new() { FullName = "Дзагоев Марат", Role = "Backend-разработчик", Description = "Разработка серверной логики, API и базы данных" },
            new() { FullName = "Тотоев Александр", Role = "Frontend-разработчик", Description = "Разработка пользовательского интерфейса и вёрстка страниц" }
        };

        return View(developers);
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}
