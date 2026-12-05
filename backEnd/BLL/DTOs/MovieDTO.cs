using Bll.DTOs;
using BLL.DTOs;

namespace Bll.DTOs
{
    public class MovieDTO
    {
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string PhotoPath { get; set; } = string.Empty;
        public string MoviePath { get; set; } = string.Empty;
        public string Runtime { get; set; } = string.Empty;
        public string Director { get; set; } = string.Empty;
        public int ReleaseYear { get; set; }
        public string Genre { get; set; } = string.Empty;
        public string Country { get; set; } = string.Empty;
        public bool IsPublished { get; set; }
        public string? UserId { get; set; }
        public List<CommentDTO> Comments { get; set; }
        public List<SessionDTO> Sessions { get; set; }

    }
}
