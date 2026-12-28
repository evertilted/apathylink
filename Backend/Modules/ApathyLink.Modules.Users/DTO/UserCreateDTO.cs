namespace ApathyLink.Modules.Users.DTO
{
    public record UserCreateDTO
    {
        public required Guid KeycloakId { get; init; }
        public required string Login { get; init; }
        public string? Nickname { get; init; }
    }
}
