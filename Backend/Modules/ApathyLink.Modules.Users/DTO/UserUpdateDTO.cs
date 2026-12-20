namespace ApathyLink.Modules.Users.DTO
{
    public record UserUpdateDTO
    {
        public string? Name { get; init; }
        public string? Nickname { get; init; }
        public string? Password { get; init; }
    }
}
