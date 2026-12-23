namespace ApathyLink.Modules.DataAccess.Models
{
    public class User
    {
        public Guid ID { get; set; } = Guid.CreateVersion7();

        public string? Name { get; set; }

        public string? Nickname { get; set; }

        public required string PasswordHash { get; set; }
    }
}
