namespace backEnd.Contracts.User
{
    public class UpdateUserRequest
    {
        public string UserName { get; set; } = string.Empty;
        public string City { get; set; } = string.Empty;
        public string FavoriteGenre { get; set; } = string.Empty;
    }
}
