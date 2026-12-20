namespace ApathyLink.Modules.Users.DTO
{
    public record UserCreateDTO
    {
        public string? Name { get; init; }
        public string? Nickname { get; init; }
        public required string Password { get; init; }
    }
}
