using GameVault.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace GameVault.Controllers
{
    public class GamesController : Controller
    {
        private readonly GameVaultContext context;

        public GamesController(GameVaultContext ctx) => context = ctx;

        public IActionResult Index()
        {
            var games = context.Games
                .Include(g => g.Genre)
                .Include(g => g.Platform)
                .OrderBy(g => g.Title)
                .ToList();
            return View(games);
        }

        public IActionResult Details(int id)
        {
            var game = context.Games
                .Include(g => g.Genre)
                .Include(g => g.Platform)
                .FirstOrDefault(g => g.Id == id);

            if (game == null)
            {
                return NotFound();
            }

            return View(game);
        }

        public IActionResult TopRated()
        {
            var games = context.Games
                .Include(g => g.Genre)
                .Include(g => g.Platform)
                .OrderByDescending(g => g.Rating)
                .Take(5)
                .ToList();
            return View(games);
        }
    }
}
