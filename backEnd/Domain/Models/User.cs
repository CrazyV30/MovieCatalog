using Microsoft.AspNetCore.Identity;

namespace Domain.Models
{
    public class User:IdentityUser
    {
        public string City { get; set; } = string.Empty;
        public string FavoriteGenre { get; set; } = string.Empty;
    }
}
