namespace UsersApi.Models
{
    public class User
    {
        public int Id { get; set; }                 // PK (auto increment)
        public string Name { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public int Age { get; set; }
    }
}
