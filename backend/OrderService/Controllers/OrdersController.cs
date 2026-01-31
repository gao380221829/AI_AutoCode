using Microsoft.AspNetCore.Mvc;
using OrderService.Data;
using OrderService.Models;
using OrderService.Services;

namespace OrderService.Controllers;

[ApiController]
[Route("api/[controller]")]
public class OrdersController : ControllerBase
{
    private readonly OrderRepository _repository;
    private readonly ProductServiceClient _productServiceClient;

    public OrdersController(OrderRepository repository, ProductServiceClient productServiceClient)
    {
        _repository = repository;
        _productServiceClient = productServiceClient;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<Order>>> GetAll()
    {
        var orders = await _repository.GetAllAsync();
        return Ok(new { data = orders });
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<Order>> GetById(int id)
    {
        var order = await _repository.GetByIdAsync(id);
        if (order == null)
        {
            return NotFound();
        }
        return Ok(new { data = order });
    }

    [HttpPost]
    public async Task<ActionResult<Order>> Create([FromBody] CreateOrderDto dto)
    {
        int userId = 1;

        foreach (var item in dto.Items)
        {
            var stockUpdated = await _productServiceClient.UpdateProductStockAsync(item.ProductId, item.Quantity);
            if (!stockUpdated)
            {
                return BadRequest(new { message = $"商品 {item.ProductName} 库存不足" });
            }
        }

        var order = await _repository.CreateAsync(dto, userId);
        return CreatedAtAction(nameof(GetById), new { id = order.Id }, new { data = order });
    }

    [HttpPut("{id}/status")]
    public async Task<ActionResult<Order>> UpdateStatus(int id, [FromBody] UpdateOrderStatusDto dto)
    {
        var order = await _repository.UpdateStatusAsync(id, dto.Status);
        if (order == null)
        {
            return NotFound();
        }
        return Ok(new { data = order });
    }
}
