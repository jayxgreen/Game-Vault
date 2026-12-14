using Microsoft.EntityFrameworkCore;

namespace GameVault.Models
{
    public class GameVaultContext : DbContext
    {
        public GameVaultContext(DbContextOptions<GameVaultContext> options)
            : base(options)
        { }

        public DbSet<Game> Games { get; set; }
        public DbSet<Genre> Genres { get; set; }
        public DbSet<Platform> Platforms { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Genre>().HasData(
                new Genre { Id = 1, Name = "Action RPG", Description = "Real-time combat with character progression and loot." },
                new Genre { Id = 2, Name = "Platformer", Description = "Precision jumping and movement through handcrafted levels." },
                new Genre { Id = 3, Name = "Shooter", Description = "Fast, aim-driven combat from a first or third person view." },
                new Genre { Id = 4, Name = "Sports", Description = "Digital versions of real-world sports." },
                new Genre { Id = 5, Name = "Sandbox", Description = "Open worlds where the player sets the goals." },
                new Genre { Id = 6, Name = "Adventure", Description = "Story-driven exploration and puzzle solving." });

            modelBuilder.Entity<Platform>().HasData(
                new Platform { Id = 1, Name = "PC" },
                new Platform { Id = 2, Name = "PlayStation 5" },
                new Platform { Id = 3, Name = "Xbox Series X" },
                new Platform { Id = 4, Name = "Nintendo Switch" });

            modelBuilder.Entity<Game>().HasData(
                new Game { Id = 1, Title = "Elden Ring", ReleaseYear = 2022, Rating = 9.5, HoursPlayed = 140, GenreId = 1, PlatformId = 2, Notes = "Huge open world with brutal, rewarding bosses." },
                new Game { Id = 2, Title = "Hades", ReleaseYear = 2020, Rating = 9.3, HoursPlayed = 75, GenreId = 1, PlatformId = 4, Notes = "Fast combat and a story that evolves every run." },
                new Game { Id = 3, Title = "Celeste", ReleaseYear = 2018, Rating = 9.0, HoursPlayed = 20, GenreId = 2, PlatformId = 4, Notes = "Tight controls and a heartfelt story about anxiety." },
                new Game { Id = 4, Title = "Super Mario Odyssey", ReleaseYear = 2017, Rating = 9.2, HoursPlayed = 45, GenreId = 2, PlatformId = 4, Notes = "Capture mechanic makes every kingdom feel fresh." },
                new Game { Id = 5, Title = "Halo Infinite", ReleaseYear = 2021, Rating = 8.4, HoursPlayed = 90, GenreId = 3, PlatformId = 3, Notes = "Classic arena feel with a grappling hook." },
                new Game { Id = 6, Title = "Apex Legends", ReleaseYear = 2019, Rating = 8.6, HoursPlayed = 220, GenreId = 3, PlatformId = 1, Notes = "Best movement in a battle royale." },
                new Game { Id = 7, Title = "NBA 2K24", ReleaseYear = 2023, Rating = 7.8, HoursPlayed = 110, GenreId = 4, PlatformId = 2, Notes = "Great for playing online with friends." },
                new Game { Id = 8, Title = "Madden NFL 24", ReleaseYear = 2023, Rating = 7.2, HoursPlayed = 60, GenreId = 4, PlatformId = 3, Notes = "Franchise mode is the main draw." },
                new Game { Id = 9, Title = "Minecraft", ReleaseYear = 2011, Rating = 9.4, HoursPlayed = 300, GenreId = 5, PlatformId = 1, Notes = "Endless building and survival with friends." },
                new Game { Id = 10, Title = "Terraria", ReleaseYear = 2011, Rating = 9.0, HoursPlayed = 120, GenreId = 5, PlatformId = 1, Notes = "Digging, building, and boss fights in 2D." },
                new Game { Id = 11, Title = "The Legend of Zelda: Breath of the Wild", ReleaseYear = 2017, Rating = 9.7, HoursPlayed = 130, GenreId = 6, PlatformId = 4, Notes = "Freedom to climb anything and go anywhere." },
                new Game { Id = 12, Title = "God of War Ragnarok", ReleaseYear = 2022, Rating = 9.1, HoursPlayed = 40, GenreId = 6, PlatformId = 2, Notes = "Cinematic combat and a great father-son story." });
        }
    }
}
