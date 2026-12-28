namespace ApathyLink.Modules.DataAccess.Models
{
    public class User
    {
        public Guid Id { get; private set; } = Guid.CreateVersion7();
        public required Guid KeycloakId { get; set; }
        public required string Login { get; set; }
        public string? Nickname { get; set; }
    }
}
