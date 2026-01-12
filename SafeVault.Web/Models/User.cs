namespace SafeVault.Web.Models
{
    public class User
    {
        public int UserID { get; set; }
        public string Username { get; set; }
        public string Email { get; set; }

        // Used only for binding input from the login/register form
        public string Password { get; set; }  

        // Stored securely in the database
        public string PasswordHash { get; set; }  

        public string Role { get; set; }
    }
}
