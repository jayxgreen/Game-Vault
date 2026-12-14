using GameVault.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace GameVault.Controllers
{
    public class GenresController : Controller
    {
        private readonly GameVaultContext context;

        public GenresController(GameVaultContext ctx) => context = ctx;

        public IActionResult Index()
        {
            var genres = context.Genres
                .Include(g => g.Games)
                .OrderBy(g => g.Name)
                .ToList();
            return View(genres);
        }
    }
}
