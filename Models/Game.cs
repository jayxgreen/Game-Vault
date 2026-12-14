using System.ComponentModel.DataAnnotations;

namespace GameVault.Models
{
    public class Game
    {
        public int Id { get; set; }

        [Required, StringLength(100)]
        public string Title { get; set; }

        [Display(Name = "Release Year")]
        public int ReleaseYear { get; set; }

        [Range(0, 10)]
        public double Rating { get; set; }

        [Display(Name = "Hours Played")]
        public int HoursPlayed { get; set; }

        public string Notes { get; set; }

        public int GenreId { get; set; }
        public Genre Genre { get; set; }

        public int PlatformId { get; set; }
        public Platform Platform { get; set; }
    }
}
