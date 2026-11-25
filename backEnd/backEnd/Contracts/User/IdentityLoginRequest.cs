namespace backEnd.Contracts.User
{
    public class IdentityLoginRequest
    {
        public string Email { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
    }
}
