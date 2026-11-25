using System.ComponentModel.DataAnnotations;

namespace backEnd.Contracts.User
{
    public class IdentityRegisterRequest
    {
        public string Email { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
        public string ConfirmPassword { get; set; } = string.Empty;
        public string UserName { get; set; } = string.Empty;
        public string City { get; set; } = string.Empty;
        public string FavoriteGenre { get; set; } = string.Empty;
    }
}
