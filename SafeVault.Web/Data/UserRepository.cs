using BCrypt.Net;
using System.Data.SqlClient;
using SafeVault.Web.Models;

namespace SafeVault.Web.Data
{
    public class UserRepository
    {
        private readonly string _connectionString;

        public UserRepository(string connectionString)
        {
            _connectionString = connectionString;
        }

        public bool RegisterUser(string username, string email, string password, string role = "user")
        {
            string passwordHash = BCrypt.Net.BCrypt.HashPassword(password);

            string query = "INSERT INTO Users (Username, Email, PasswordHash, Role) VALUES (@Username, @Email, @PasswordHash, @Role)";
            using var connection = new SqlConnection(_connectionString);
            using var command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@Username", username);
            command.Parameters.AddWithValue("@Email", email);
            command.Parameters.AddWithValue("@PasswordHash", passwordHash);
            command.Parameters.AddWithValue("@Role", role);

            connection.Open();
            return command.ExecuteNonQuery() > 0;
        }

        public User? AuthenticateUser(string username, string password)
        {
            string query = "SELECT UserID, Username, Email, PasswordHash, Role FROM Users WHERE Username = @Username";
            using var connection = new SqlConnection(_connectionString);
            using var command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@Username", username);

            connection.Open();
            using var reader = command.ExecuteReader();
            if (reader.Read())
            {
                string storedHash = reader["PasswordHash"].ToString()!;
                if (BCrypt.Net.BCrypt.Verify(password, storedHash))
                {
                    return new User
                    {
                        UserID = (int)reader["UserID"],
                        Username = reader["Username"].ToString()!,
                        Email = reader["Email"].ToString()!,
                        Role = reader["Role"].ToString()!
                    };
                }
            }
            return null;
        }
    }
}
