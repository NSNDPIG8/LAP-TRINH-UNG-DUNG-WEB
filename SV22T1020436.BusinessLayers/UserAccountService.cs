using Microsoft.Data.SqlClient;
using SV22T1020436.Models.Security;

namespace SV22T1020436.BusinessLayers
{
    /// <summary>
    /// Implementation của IUserAccountService
    /// </summary>
    public class UserAccountService : IUserAccountService
    {
        private readonly string _connectionString;

        public UserAccountService(string connectionString)
        {
            _connectionString = connectionString;
        }

        public async Task<UserAccount?> Authenticate(string email, string password)
        {
            try
            {
                using var connection = new SqlConnection(_connectionString);
                await connection.OpenAsync();

                var command = new SqlCommand(@"
                    SELECT u.UserID, u.UserName, u.DisplayName, u.Email, u.Photo,
                           ISNULL(STUFF((
                                SELECT ',' + r.RoleName 
                                FROM UserRoles ur 
                                INNER JOIN Roles r ON ur.RoleID = r.RoleID 
                                WHERE ur.UserID = u.UserID 
                                FOR XML PATH('')), 1, 1, ''), '') AS RoleNames
                    FROM Users u
                    WHERE u.Email = @Email AND u.Password = @Password AND u.IsLocked = 0", connection);

                command.Parameters.AddWithValue("@Email", email);
                command.Parameters.AddWithValue("@Password", password);

                using var reader = await command.ExecuteReaderAsync();
                if (await reader.ReadAsync())
                {
                    return new UserAccount
                    {
                        UserId = reader["UserID"]?.ToString() ?? "",
                        UserName = reader["UserName"]?.ToString() ?? "",
                        DisplayName = reader["DisplayName"]?.ToString() ?? "",
                        Email = reader["Email"]?.ToString() ?? "",
                        Photo = reader["Photo"]?.ToString() ?? "",
                        RoleNames = reader["RoleNames"]?.ToString() ?? ""
                    };
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error authenticating user: {ex.Message}");
            }
            return null;
        }

        public async Task<UserAccount?> GetUserById(string userId)
        {
            try
            {
                using var connection = new SqlConnection(_connectionString);
                await connection.OpenAsync();

                var command = new SqlCommand(@"
                    SELECT u.UserID, u.UserName, u.DisplayName, u.Email, u.Photo,
                           ISNULL(STUFF((
                                SELECT ',' + r.RoleName 
                                FROM UserRoles ur 
                                INNER JOIN Roles r ON ur.RoleID = r.RoleID 
                                WHERE ur.UserID = u.UserID 
                                FOR XML PATH('')), 1, 1, ''), '') AS RoleNames
                    FROM Users u
                    WHERE u.UserID = @UserID", connection);

                command.Parameters.AddWithValue("@UserID", userId);

                using var reader = await command.ExecuteReaderAsync();
                if (await reader.ReadAsync())
                {
                    return new UserAccount
                    {
                        UserId = reader["UserID"]?.ToString() ?? "",
                        UserName = reader["UserName"]?.ToString() ?? "",
                        DisplayName = reader["DisplayName"]?.ToString() ?? "",
                        Email = reader["Email"]?.ToString() ?? "",
                        Photo = reader["Photo"]?.ToString() ?? "",
                        RoleNames = reader["RoleNames"]?.ToString() ?? ""
                    };
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error getting user: {ex.Message}");
            }
            return null;
        }

        public async Task<bool> ChangePassword(string userId, string oldPassword, string newPassword)
        {
            try
            {
                using var connection = new SqlConnection(_connectionString);
                await connection.OpenAsync();

                SqlCommand command;
                if (string.IsNullOrEmpty(oldPassword))
                {
                    command = new SqlCommand(
                        "UPDATE Users SET Password = @NewPassword WHERE UserID = @UserID", connection);
                }
                else
                {
                    command = new SqlCommand(
                        "UPDATE Users SET Password = @NewPassword WHERE UserID = @UserID AND Password = @OldPassword", connection);
                    command.Parameters.AddWithValue("@OldPassword", oldPassword);
                }

                command.Parameters.AddWithValue("@UserID", userId);
                command.Parameters.AddWithValue("@NewPassword", newPassword);

                return await command.ExecuteNonQueryAsync() > 0;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error changing password: {ex.Message}");
                return false;
            }
        }

        public async Task<bool> CreateUser(string userName, string displayName, string email, string password)
        {
            try
            {
                using var connection = new SqlConnection(_connectionString);
                await connection.OpenAsync();

                string newUserId = Guid.NewGuid().ToString("N")[..8];

                var command = new SqlCommand(@"
                    INSERT INTO Users (UserID, UserName, DisplayName, Email, Password, Photo, IsLocked)
                    VALUES (@UserID, @UserName, @DisplayName, @Email, @Password, @Photo, 0)", connection);

                command.Parameters.AddWithValue("@UserID", newUserId);
                command.Parameters.AddWithValue("@UserName", userName);
                command.Parameters.AddWithValue("@DisplayName", displayName);
                command.Parameters.AddWithValue("@Email", email);
                command.Parameters.AddWithValue("@Password", password);
                command.Parameters.AddWithValue("@Photo", "nophoto.png");

                int rows = await command.ExecuteNonQueryAsync();
                if (rows > 0)
                    await AssignDefaultRole(newUserId);

                return rows > 0;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error creating user: {ex.Message}");
                return false;
            }
        }

        public async Task<bool> EmailExists(string email)
        {
            try
            {
                using var connection = new SqlConnection(_connectionString);
                await connection.OpenAsync();

                var command = new SqlCommand("SELECT COUNT(*) FROM Users WHERE Email = @Email", connection);
                command.Parameters.AddWithValue("@Email", email);

                int count = Convert.ToInt32(await command.ExecuteScalarAsync() ?? 0);
                return count > 0;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error checking email: {ex.Message}");
                return false;
            }
        }

        private async Task AssignDefaultRole(string userId)
        {
            try
            {
                using var connection = new SqlConnection(_connectionString);
                await connection.OpenAsync();

                var command = new SqlCommand(@"
                    INSERT INTO UserRoles (UserID, RoleID)
                    SELECT @UserID, RoleID FROM Roles WHERE RoleName = 'Employee'", connection);

                command.Parameters.AddWithValue("@UserID", userId);
                await command.ExecuteNonQueryAsync();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error assigning role: {ex.Message}");
            }
        }
    }
}
