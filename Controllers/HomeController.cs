using GameVault.Models;
using Microsoft.AspNetCore.Mvc;

namespace GameVault.Controllers
{
    public class HomeController : Controller
    {
        private readonly GameVaultContext context;

        public HomeController(GameVaultContext ctx) => context = ctx;

        public IActionResult Index()
        {
            ViewBag.GameCount = context.Games.Count();
            ViewBag.GenreCount = context.Genres.Count();
            ViewBag.TotalHours = context.Games.Sum(g => g.HoursPlayed);
            return View();
        }

        public IActionResult Hobby() => View();

        public IActionResult AboutMe() => View();
    }
}
