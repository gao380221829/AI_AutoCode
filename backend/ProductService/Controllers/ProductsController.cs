using Microsoft.AspNetCore.Mvc;
using ProductService.Data;
using ProductService.Models;

namespace ProductService.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ProductsController : ControllerBase
{
    private readonly ProductRepository _repository;

    public ProductsController(ProductRepository repository)
    {
        _repository = repository;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<Product>>> GetAll()
    {
        var products = await _repository.GetAllAsync();
        return Ok(new { data = products });
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<Product>> GetById(int id)
    {
        var product = await _repository.GetByIdAsync(id);
        if (product == null)
        {
            return NotFound();
        }
        return Ok(new { data = product });
    }

    [HttpPost]
    public async Task<ActionResult<Product>> Create([FromBody] CreateProductDto dto)
    {
        var product = await _repository.CreateAsync(dto);
        return CreatedAtAction(nameof(GetById), new { id = product.Id }, new { data = product });
    }

    [HttpPut("{id}")]
    public async Task<ActionResult<Product>> Update(int id, [FromBody] UpdateProductDto dto)
    {
        var product = await _repository.UpdateAsync(id, dto);
        if (product == null)
        {
            return NotFound();
        }
        return Ok(new { data = product });
    }

    [HttpDelete("{id}")]
    public async Task<ActionResult> Delete(int id)
    {
        var success = await _repository.DeleteAsync(id);
        if (!success)
        {
            return NotFound();
        }
        return NoContent();
    }

    [HttpPost("{id}/stock")]
    public async Task<ActionResult> UpdateStock(int id, [FromBody] int quantity)
    {
        var success = await _repository.UpdateStockAsync(id, quantity);
        if (!success)
        {
            return BadRequest(new { message = "库存不足或商品不存在" });
        }
        return Ok(new { message = "库存更新成功" });
    }
}
