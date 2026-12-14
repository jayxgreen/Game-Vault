using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace GameVault.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Genres",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Genres", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Platforms",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Platforms", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Games",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Title = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    ReleaseYear = table.Column<int>(type: "int", nullable: false),
                    Rating = table.Column<double>(type: "float", nullable: false),
                    HoursPlayed = table.Column<int>(type: "int", nullable: false),
                    Notes = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    GenreId = table.Column<int>(type: "int", nullable: false),
                    PlatformId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Games", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Games_Genres_GenreId",
                        column: x => x.GenreId,
                        principalTable: "Genres",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Games_Platforms_PlatformId",
                        column: x => x.PlatformId,
                        principalTable: "Platforms",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.InsertData(
                table: "Genres",
                columns: new[] { "Id", "Description", "Name" },
                values: new object[,]
                {
                    { 1, "Real-time combat with character progression and loot.", "Action RPG" },
                    { 2, "Precision jumping and movement through handcrafted levels.", "Platformer" },
                    { 3, "Fast, aim-driven combat from a first or third person view.", "Shooter" },
                    { 4, "Digital versions of real-world sports.", "Sports" },
                    { 5, "Open worlds where the player sets the goals.", "Sandbox" },
                    { 6, "Story-driven exploration and puzzle solving.", "Adventure" }
                });

            migrationBuilder.InsertData(
                table: "Platforms",
                columns: new[] { "Id", "Name" },
                values: new object[,]
                {
                    { 1, "PC" },
                    { 2, "PlayStation 5" },
                    { 3, "Xbox Series X" },
                    { 4, "Nintendo Switch" }
                });

            migrationBuilder.InsertData(
                table: "Games",
                columns: new[] { "Id", "GenreId", "HoursPlayed", "Notes", "PlatformId", "Rating", "ReleaseYear", "Title" },
                values: new object[,]
                {
                    { 1, 1, 140, "Huge open world with brutal, rewarding bosses.", 2, 9.5, 2022, "Elden Ring" },
                    { 2, 1, 75, "Fast combat and a story that evolves every run.", 4, 9.3000000000000007, 2020, "Hades" },
                    { 3, 2, 20, "Tight controls and a heartfelt story about anxiety.", 4, 9.0, 2018, "Celeste" },
                    { 4, 2, 45, "Capture mechanic makes every kingdom feel fresh.", 4, 9.1999999999999993, 2017, "Super Mario Odyssey" },
                    { 5, 3, 90, "Classic arena feel with a grappling hook.", 3, 8.4000000000000004, 2021, "Halo Infinite" },
                    { 6, 3, 220, "Best movement in a battle royale.", 1, 8.5999999999999996, 2019, "Apex Legends" },
                    { 7, 4, 110, "Great for playing online with friends.", 2, 7.7999999999999998, 2023, "NBA 2K24" },
                    { 8, 4, 60, "Franchise mode is the main draw.", 3, 7.2000000000000002, 2023, "Madden NFL 24" },
                    { 9, 5, 300, "Endless building and survival with friends.", 1, 9.4000000000000004, 2011, "Minecraft" },
                    { 10, 5, 120, "Digging, building, and boss fights in 2D.", 1, 9.0, 2011, "Terraria" },
                    { 11, 6, 130, "Freedom to climb anything and go anywhere.", 4, 9.6999999999999993, 2017, "The Legend of Zelda: Breath of the Wild" },
                    { 12, 6, 40, "Cinematic combat and a great father-son story.", 2, 9.0999999999999996, 2022, "God of War Ragnarok" }
                });

            migrationBuilder.CreateIndex(
                name: "IX_Games_GenreId",
                table: "Games",
                column: "GenreId");

            migrationBuilder.CreateIndex(
                name: "IX_Games_PlatformId",
                table: "Games",
                column: "PlatformId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Games");

            migrationBuilder.DropTable(
                name: "Genres");

            migrationBuilder.DropTable(
                name: "Platforms");
        }
    }
}
