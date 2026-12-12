namespace QueueLess.Models
{
    public enum UserRoles
    {
        Customer,
        Staff,
        Admin
    }
    public class User
    {
        public int Id {get; set;}

        public required string FullName {get; set;}

        public required string Email {get; set;}

        public string PasswordHash {get; private set;} = string.Empty;

        public void SetPasswordHash(string hash)
        {
            PasswordHash = hash;
        }

        public UserRoles Role {get; set;} = UserRoles.Customer;

        public bool IsActive {get; set;} = true;

        public DateTime CreatedAt {get; set;} = DateTime.UtcNow;

        
    }
}