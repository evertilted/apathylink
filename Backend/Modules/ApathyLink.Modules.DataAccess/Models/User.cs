namespace ApathyLink.Modules.DataAccess.Models
{
    public class User
    {
        public required Guid Id { get; set; }
        public required string Login { get; set; }
        public string? Nickname { get; set; }
    }
}
