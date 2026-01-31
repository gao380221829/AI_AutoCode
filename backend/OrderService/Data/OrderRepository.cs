using Dapper;
using Npgsql;
using OrderService.Models;

namespace OrderService.Data;

public class OrderRepository
{
    private readonly string _connectionString;

    public OrderRepository(IConfiguration configuration)
    {
        _connectionString = configuration.GetConnectionString("DefaultConnection") 
            ?? throw new ArgumentNullException(nameof(configuration));
    }

    public async Task<IEnumerable<Order>> GetAllAsync()
    {
        using var connection = new NpgsqlConnection(_connectionString);
        const string sql = "SELECT * FROM Orders ORDER BY CreatedAt DESC";
        var orders = await connection.QueryAsync<Order>(sql);
        
        foreach (var order in orders)
        {
            order.Items = (await connection.QueryAsync<OrderItem>(
                "SELECT * FROM OrderItems WHERE OrderId = @OrderId", 
                new { OrderId = order.Id })).ToList();
        }
        
        return orders;
    }

    public async Task<IEnumerable<Order>> GetByUserIdAsync(int userId)
    {
        using var connection = new NpgsqlConnection(_connectionString);
        const string sql = "SELECT * FROM Orders WHERE UserId = @UserId ORDER BY CreatedAt DESC";
        var orders = await connection.QueryAsync<Order>(sql, new { UserId = userId });
        
        foreach (var order in orders)
        {
            order.Items = (await connection.QueryAsync<OrderItem>(
                "SELECT * FROM OrderItems WHERE OrderId = @OrderId", 
                new { OrderId = order.Id })).ToList();
        }
        
        return orders;
    }

    public async Task<Order?> GetByIdAsync(int id)
    {
        using var connection = new NpgsqlConnection(_connectionString);
        const string sql = "SELECT * FROM Orders WHERE Id = @Id";
        var order = await connection.QueryFirstOrDefaultAsync<Order>(sql, new { Id = id });
        
        if (order != null)
        {
            order.Items = (await connection.QueryAsync<OrderItem>(
                "SELECT * FROM OrderItems WHERE OrderId = @OrderId", 
                new { OrderId = order.Id })).ToList();
        }
        
        return order;
    }

    public async Task<Order> CreateAsync(CreateOrderDto dto, int userId)
    {
        using var connection = new NpgsqlConnection(_connectionString);
        
        var orderNumber = $"ORD{DateTime.Now:yyyyMMddHHmmss}{new Random().Next(1000, 9999)}";
        
        const string orderSql = @"
            INSERT INTO Orders (OrderNumber, UserId, Status, TotalAmount, CreatedAt)
            VALUES (@OrderNumber, @UserId, @Status, @TotalAmount, @CreatedAt)
            RETURNING *";
        
        var order = new Order
        {
            OrderNumber = orderNumber,
            UserId = userId,
            Status = "pending",
            TotalAmount = dto.TotalAmount,
            CreatedAt = DateTime.UtcNow
        };

        var createdOrder = await connection.QuerySingleAsync<Order>(orderSql, order);
        
        foreach (var item in dto.Items)
        {
            const string itemSql = @"
                INSERT INTO OrderItems (OrderId, ProductId, ProductName, ProductImage, Price, Quantity)
                VALUES (@OrderId, @ProductId, @ProductName, @ProductImage, @Price, @Quantity)
                RETURNING *";
            
            await connection.ExecuteAsync(itemSql, new
            {
                OrderId = createdOrder.Id,
                item.ProductId,
                item.ProductName,
                item.ProductImage,
                item.Price,
                item.Quantity
            });
        }

        createdOrder.Items = (await connection.QueryAsync<OrderItem>(
            "SELECT * FROM OrderItems WHERE OrderId = @OrderId", 
            new { OrderId = createdOrder.Id })).ToList();
        
        return createdOrder;
    }

    public async Task<Order?> UpdateStatusAsync(int id, string status)
    {
        using var connection = new NpgsqlConnection(_connectionString);
        const string sql = @"
            UPDATE Orders 
            SET Status = @Status, UpdatedAt = @UpdatedAt
            WHERE Id = @Id
            RETURNING *";

        var order = await connection.QueryFirstOrDefaultAsync<Order>(sql, new
        {
            Id = id,
            Status = status,
            UpdatedAt = DateTime.UtcNow
        });
        
        if (order != null)
        {
            order.Items = (await connection.QueryAsync<OrderItem>(
                "SELECT * FROM OrderItems WHERE OrderId = @OrderId", 
                new { OrderId = order.Id })).ToList();
        }
        
        return order;
    }
}
