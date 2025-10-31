using System.Data;
using Microsoft.Data.SqlClient;
using Task_Management.Application.Interfaces;
using Task_Management.Domain.Entities;
using Task_Management.Persistence.Data;


namespace TaskManagement.Infrastructure.Persistence
{
    public class UserRepository : IUserRepository
    {
        private readonly DbHelper _db; // You had this helper earlier
        public UserRepository(DbHelper db) => _db = db;

        public async Task AddUserAsync(User user)
        {
            using var conn = _db.GetConnection();
            using var cmd = new SqlCommand("InsertUser", conn) { CommandType = CommandType.StoredProcedure };
            cmd.Parameters.AddWithValue("@UserName", user.UserName);
            cmd.Parameters.AddWithValue("@Email", user.Email);
            cmd.Parameters.AddWithValue("@PasswordHash", user.PasswordHash);
            cmd.Parameters.AddWithValue("@Role", string.IsNullOrEmpty(user.Role) ? (object)DBNull.Value : user.Role);
            cmd.Parameters.AddWithValue("@Status", string.IsNullOrEmpty(user.Status) ? "Active" : user.Status);

            await conn.OpenAsync();
            await cmd.ExecuteNonQueryAsync();
            // if stored proc outputs new ID, capture it here and set user.UserID
        }

        public async Task<User?> ValidateUserLoginAsync(string email, string passwordHash)
        {
            using var conn = _db.GetConnection();
            using var cmd = new SqlCommand("ValidateUserLogin", conn) { CommandType = CommandType.StoredProcedure };
            cmd.Parameters.AddWithValue("@Email", email);
            cmd.Parameters.AddWithValue("@PasswordHash", passwordHash);
            await conn.OpenAsync();
            using var reader = await cmd.ExecuteReaderAsync();
            if (await reader.ReadAsync())
            {
                return new User {
                    UserID = (int)reader["UserID"],
                    UserName = reader["UserName"].ToString() ?? "",
                    Email = reader["Email"].ToString() ?? "",
                    PasswordHash = reader["PasswordHash"].ToString() ?? "",
                    Role = reader["Role"].ToString() ?? "",
                    Status = reader["Status"].ToString() ?? ""
                };
            }
            return null;
        }

        public async Task<List<User>> GetAllUsersAsync()
        {
            var users = new List<User>();
            using var conn = _db.GetConnection();
            using var cmd = new SqlCommand("GetAllUsers", conn) { CommandType = CommandType.StoredProcedure };
            await conn.OpenAsync();
            using var reader = await cmd.ExecuteReaderAsync();
            while (await reader.ReadAsync())
            {
                users.Add(new User {
                    UserID = (int)reader["UserID"],
                    UserName = reader["UserName"].ToString() ?? "",
                    Email = reader["Email"].ToString() ?? "",
                    PasswordHash = reader["PasswordHash"].ToString() ?? "",
                    Role = reader["Role"].ToString() ?? "",
                    Status = reader["Status"].ToString() ?? ""
                });
            }
            return users;
        }

        public async Task<User?> GetUserByIdAsync(int id)
        {
            using var conn = _db.GetConnection();
            using var cmd = new SqlCommand("GetUserById", conn) { CommandType = CommandType.StoredProcedure };
            cmd.Parameters.AddWithValue("@UserID", id);
            await conn.OpenAsync();
            using var reader = await cmd.ExecuteReaderAsync();
            if (await reader.ReadAsync())
            {
                return new User {
                    UserID = (int)reader["UserID"],
                    UserName = reader["UserName"].ToString() ?? "",
                    Email = reader["Email"].ToString() ?? "",
                    // PasswordHash = reader["PasswordHash"].ToString() ?? "",
                    Role = reader["Role"].ToString() ?? "",
                    Status = reader["Status"].ToString() ?? ""
                };
            }
            return null;
        }

       public async Task<string> UpdateUserAsync(int userId, User user)
{
    using var conn = _db.GetConnection();
    using var cmd = new SqlCommand("UpdateUser", conn) { CommandType = CommandType.StoredProcedure };
    cmd.Parameters.AddWithValue("@UserID", userId);
    cmd.Parameters.AddWithValue("@UserName", user.UserName);
    cmd.Parameters.AddWithValue("@Email", user.Email);
    cmd.Parameters.AddWithValue("@PasswordHash", user.PasswordHash);
    cmd.Parameters.AddWithValue("@Role", user.Role);
    cmd.Parameters.AddWithValue("@Status", user.Status);

    await conn.OpenAsync();
    int rowsAffected = await cmd.ExecuteNonQueryAsync();

    return rowsAffected > 0 ? "User updated successfully." : "No user found with the given ID.";
}

// In UserRepository class
public async Task<User?> GetUserByEmailForLoginAsync(string email)
{
    using var conn = _db.GetConnection();
    
    // Use a stored procedure or direct SQL that includes PasswordHash
    using var cmd = new SqlCommand("GetUserByEmailForLogin", conn) 
    { 
        CommandType = CommandType.StoredProcedure 
    };
    cmd.Parameters.AddWithValue("@Email", email);
    
    await conn.OpenAsync();
    using var reader = await cmd.ExecuteReaderAsync();
    
    if (await reader.ReadAsync())
    {
        return new User 
        {
            UserID = (int)reader["UserID"],
            UserName = reader["UserName"].ToString() ?? "",
            Email = reader["Email"].ToString() ?? "",
            PasswordHash = reader["PasswordHash"].ToString() ?? "",
            Role = reader["Role"].ToString() ?? "",
            Status = reader["Status"].ToString() ?? ""
        };
    }
    return null;
}
       

        public async Task<string> DeleteUserAsync(int userId)
{
    using var conn = _db.GetConnection();
    using var cmd = new SqlCommand("DeleteUser", conn) { CommandType = CommandType.StoredProcedure };
    cmd.Parameters.AddWithValue("@UserID", userId);
    await conn.OpenAsync();
    int rowsAffected = await cmd.ExecuteNonQueryAsync();

    return rowsAffected > 0 ? "User deleted successfully." : "No user found with the given ID.";
}

    }
}
