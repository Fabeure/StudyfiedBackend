namespace StudyfiedBackend.Dtos
{
    // What clients may see of a user: never the password hash or other Identity internals.
    public class UserResponse
    {
        public string Id { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
    }
}
