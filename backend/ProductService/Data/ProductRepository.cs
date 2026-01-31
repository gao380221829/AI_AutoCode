using Dapper;
using Npgsql;
using ProductService.Models;

namespace ProductService.Data;

public class ProductRepository
{
    private readonly string _connectionString;

    public ProductRepository(IConfiguration configuration)
    {
        _connectionString = configuration.GetConnectionString("DefaultConnection") 
            ?? throw new ArgumentNullException(nameof(configuration));
    }

    public async Task<IEnumerable<Product>> GetAllAsync()
    {
        using var connection = new NpgsqlConnection(_connectionString);
        const string sql = "SELECT * FROM Products WHERE IsActive = true ORDER BY CreatedAt DESC";
        return await connection.QueryAsync<Product>(sql);
    }

    public async Task<Product?> GetByIdAsync(int id)
    {
        using var connection = new NpgsqlConnection(_connectionString);
        const string sql = "SELECT * FROM Products WHERE Id = @Id AND IsActive = true";
        return await connection.QueryFirstOrDefaultAsync<Product>(sql, new { Id = id });
    }

    public async Task<Product> CreateAsync(CreateProductDto dto)
    {
        using var connection = new NpgsqlConnection(_connectionString);
        const string sql = @"
            INSERT INTO Products (Name, Description, Price, Stock, Image, Category, CreatedAt)
            VALUES (@Name, @Description, @Price, @Stock, @Image, @Category, @CreatedAt)
            RETURNING *";
        
        var product = new Product
        {
            Name = dto.Name,
            Description = dto.Description,
            Price = dto.Price,
            Stock = dto.Stock,
            Image = dto.Image,
            Category = dto.Category,
            CreatedAt = DateTime.UtcNow
        };

        return await connection.QuerySingleAsync<Product>(sql, product);
    }

    public async Task<Product?> UpdateAsync(int id, UpdateProductDto dto)
    {
        using var connection = new NpgsqlConnection(_connectionString);
        const string sql = @"
            UPDATE Products 
            SET Name = COALESCE(@Name, Name),
                Description = COALESCE(@Description, Description),
                Price = COALESCE(@Price, Price),
                Stock = COALESCE(@Stock, Stock),
                Image = COALESCE(@Image, Image),
                Category = COALESCE(@Category, Category),
                IsActive = COALESCE(@IsActive, IsActive),
                UpdatedAt = @UpdatedAt
            WHERE Id = @Id AND IsActive = true
            RETURNING *";

        return await connection.QueryFirstOrDefaultAsync<Product>(sql, new
        {
            Id = id,
            dto.Name,
            dto.Description,
            dto.Price,
            dto.Stock,
            dto.Image,
            dto.Category,
            dto.IsActive,
            UpdatedAt = DateTime.UtcNow
        });
    }

    public async Task<bool> DeleteAsync(int id)
    {
        using var connection = new NpgsqlConnection(_connectionString);
        const string sql = "UPDATE Products SET IsActive = false WHERE Id = @Id";
        var rowsAffected = await connection.ExecuteAsync(sql, new { Id = id });
        return rowsAffected > 0;
    }

    public async Task<bool> UpdateStockAsync(int id, int quantity)
    {
        using var connection = new NpgsqlConnection(_connectionString);
        const string sql = @"
            UPDATE Products 
            SET Stock = Stock - @Quantity,
                UpdatedAt = @UpdatedAt
            WHERE Id = @Id AND Stock >= @Quantity";
        
        var rowsAffected = await connection.ExecuteAsync(sql, new
        {
            Id = id,
            Quantity = quantity,
            UpdatedAt = DateTime.UtcNow
        });
        
        return rowsAffected > 0;
    }
}
