using Dapper;
using Npgsql;
using UserService.Models;
using System.Security.Cryptography;
using System.Text;

namespace UserService.Data;

public class UserRepository
{
    private readonly string _connectionString;

    public UserRepository(IConfiguration configuration)
    {
        _connectionString = configuration.GetConnectionString("DefaultConnection") 
            ?? throw new ArgumentNullException(nameof(configuration));
    }

    public async Task<User?> GetByUsernameAsync(string username)
    {
        using var connection = new NpgsqlConnection(_connectionString);
        const string sql = "SELECT * FROM Users WHERE Username = @Username";
        return await connection.QueryFirstOrDefaultAsync<User>(sql, new { Username = username });
    }

    public async Task<User?> GetByIdAsync(int id)
    {
        using var connection = new NpgsqlConnection(_connectionString);
        const string sql = "SELECT Id, Username, Email, Phone, Address, CreatedAt, UpdatedAt FROM Users WHERE Id = @Id";
        return await connection.QueryFirstOrDefaultAsync<User>(sql, new { Id = id });
    }

    public async Task<User?> GetByEmailAsync(string email)
    {
        using var connection = new NpgsqlConnection(_connectionString);
        const string sql = "SELECT * FROM Users WHERE Email = @Email";
        return await connection.QueryFirstOrDefaultAsync<User>(sql, new { Email = email });
    }

    public async Task<User> CreateAsync(RegisterDto dto)
    {
        using var connection = new NpgsqlConnection(_connectionString);
        
        var hashedPassword = HashPassword(dto.Password);
        
        const string sql = @"
            INSERT INTO Users (Username, Email, Password, Phone, Address, CreatedAt)
            VALUES (@Username, @Email, @Password, @Phone, @Address, @CreatedAt)
            RETURNING *";
        
        var user = new User
        {
            Username = dto.Username,
            Email = dto.Email,
            Password = hashedPassword,
            Phone = dto.Phone,
            Address = dto.Address,
            CreatedAt = DateTime.UtcNow
        };

        var createdUser = await connection.QuerySingleAsync<User>(sql, user);
        createdUser.Password = "";
        return createdUser;
    }

    public async Task<User?> UpdateAsync(int id, UpdateUserDto dto)
    {
        using var connection = new NpgsqlConnection(_connectionString);
        const string sql = @"
            UPDATE Users 
            SET Email = COALESCE(@Email, Email),
                Phone = COALESCE(@Phone, Phone),
                Address = COALESCE(@Address, Address),
                UpdatedAt = @UpdatedAt
            WHERE Id = @Id
            RETURNING Id, Username, Email, Phone, Address, CreatedAt, UpdatedAt";

        return await connection.QueryFirstOrDefaultAsync<User>(sql, new
        {
            Id = id,
            dto.Email,
            dto.Phone,
            dto.Address,
            UpdatedAt = DateTime.UtcNow
        });
    }

    public bool VerifyPassword(string password, string hash)
    {
        var parts = hash.Split(':');
        if (parts.Length != 2) return false;
        
        var salt = Convert.FromBase64String(parts[0]);
        var key = Convert.FromBase64String(parts[1]);
        
        using var hmac = new HMACSHA256(salt);
        var computedHash = hmac.ComputeHash(Encoding.UTF8.GetBytes(password));
        
        return computedHash.SequenceEqual(key);
    }

    private string HashPassword(string password)
    {
        using var hmac = new HMACSHA256();
        var salt = hmac.Key;
        var hash = hmac.ComputeHash(Encoding.UTF8.GetBytes(password));
        
        return $"{Convert.ToBase64String(salt)}:{Convert.ToBase64String(hash)}";
    }
}
