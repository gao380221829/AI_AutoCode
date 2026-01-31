using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using UserService.Data;
using UserService.Models;
using UserService.Services;

namespace UserService.Controllers;

[ApiController]
[Route("api/[controller]")]
public class UsersController : ControllerBase
{
    private readonly UserRepository _repository;
    private readonly JwtService _jwtService;

    public UsersController(UserRepository repository, JwtService jwtService)
    {
        _repository = repository;
        _jwtService = jwtService;
    }

    [HttpPost("register")]
    public async Task<ActionResult<User>> Register([FromBody] RegisterDto dto)
    {
        var existingUser = await _repository.GetByUsernameAsync(dto.Username);
        if (existingUser != null)
        {
            return BadRequest(new { message = "用户名已存在" });
        }

        var existingEmail = await _repository.GetByEmailAsync(dto.Email);
        if (existingEmail != null)
        {
            return BadRequest(new { message = "邮箱已被使用" });
        }

        var user = await _repository.CreateAsync(dto);
        return CreatedAtAction(nameof(GetById), new { id = user.Id }, new { data = user });
    }

    [HttpPost("login")]
    public async Task<ActionResult<LoginResponse>> Login([FromBody] LoginDto dto)
    {
        var user = await _repository.GetByUsernameAsync(dto.Username);
        if (user == null || !_repository.VerifyPassword(dto.Password, user.Password))
        {
            return Unauthorized(new { message = "用户名或密码错误" });
        }

        user.Password = "";
        var token = _jwtService.GenerateToken(user);

        return Ok(new { data = new LoginResponse { Token = token, User = user } });
    }

    [HttpGet("profile")]
    [Authorize]
    public async Task<ActionResult<User>> GetProfile()
    {
        var userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? "0");
        var user = await _repository.GetByIdAsync(userId);
        
        if (user == null)
        {
            return NotFound();
        }

        return Ok(new { data = user });
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<User>> GetById(int id)
    {
        var user = await _repository.GetByIdAsync(id);
        if (user == null)
        {
            return NotFound();
        }
        return Ok(new { data = user });
    }

    [HttpPut("profile")]
    [Authorize]
    public async Task<ActionResult<User>> UpdateProfile([FromBody] UpdateUserDto dto)
    {
        var userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? "0");
        var user = await _repository.UpdateAsync(userId, dto);
        
        if (user == null)
        {
            return NotFound();
        }

        return Ok(new { data = user });
    }
}
