using System.ComponentModel.DataAnnotations;

namespace backEnd.Contracts.Movie
{
    public class CreateMovieRequest
    {
        public string Title { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string PhotoPath { get; set; } = string.Empty;
        public string MoviePath { get; set; } = string.Empty;
        public string Runtime { get; set; } = string.Empty;
        public string Director { get; set; } = string.Empty;
        public int ReleaseYear { get; set; }
        public string Genre { get; set; } = string.Empty;
        public string Country { get; set; } = string.Empty;
        public bool IsPublished { get; set; } = false;
        public string? UserId { get; set; }
    }
}
