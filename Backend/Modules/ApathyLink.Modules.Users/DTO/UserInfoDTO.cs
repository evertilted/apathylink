namespace ApathyLink.Modules.Users.DTO
{
    public record UserInfoDTO
    {
        public required Guid ID { get; init; }
        public string? Name { get; init; }
        public string? Nickname { get; init; }
    }
}
