namespace ApathyLink.Modules.DataAccess.Models
{
    public class User
    {
        public int ID { get; set; }

        public string? Name { get; set; }

        public string? Nickname { get; set; }

        public required string PasswordHash { get; set; }
    }
}
