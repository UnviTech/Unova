using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

using Unova.App.Contracts;
using Unova.Contracts.DTOs.Auth;
using Unova.Contracts.DTOs.Create;
using Unova.Contracts.DTOs.Read;
using Unova.Contracts.Responses;

namespace Unova.API.Controllers;

[ApiController]
[Route("api/auth")]
public class AuthController : ControllerBase
{
    private readonly IAuthService _authService;
    private readonly IUserService _userService;

    public AuthController(IAuthService authService, IUserService userService)
    {
        _authService = authService;
        _userService = userService;
    }

    [HttpPost]
    [Route("register")]
    [Authorize(Policy = "admin")]
    public async Task<ActionResult<UserReadDto>> Register([FromBody] UserCreateDto dto) =>
        Ok(await _userService.Create(dto));

    [HttpPost]
    [Route("login")]
    public async Task<ActionResult<AuthResponse>> Login([FromBody] LoginDto dto) =>
        Ok(await _authService.Login(dto));

    [HttpPost]
    [Route("admin/add")]
    [Authorize(Policy = "admin")]
    public async Task<IActionResult> MakeAdmin([FromBody] ClaimDto dto)
    {
        await _authService.MakeAdmin(dto);
        return NoContent();
    }

    [HttpPost]
    [Route("admin/remove")]
    [Authorize(Policy = "admin")]
    public async Task<IActionResult> RemoveAdmin([FromBody] ClaimDto dto)
    {
        await _authService.RemoveAdmin(dto);
        return NoContent();
    }
}
