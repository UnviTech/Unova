using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Unova.Contracts.DTOs.Auth;
using Unova.Contracts.Responses;

namespace Unova.App.Services;

public class AuthService : IAuthService
{
    private readonly UserManager<User> _userManager;
    private readonly SignInManager<User> _signInManager;
    private readonly IConfiguration _configuration;
    private readonly UnovaDbContext _context;

    public AuthService(UserManager<User> userManager,
        SignInManager<User> signInManager,
        IConfiguration configuration, UnovaDbContext context)
    {
        _userManager = userManager;
        _signInManager = signInManager;
        _configuration = configuration;
        _context = context;
    }

    public async Task<AuthResponse> Login(LoginDto dto)
    {
        const string LOGIN_ERROR_MSG = "Email o contraseña incorrectos";

        var user = await _userManager.FindByEmailAsync(dto.Email)
            ?? throw new BadRequestException(LOGIN_ERROR_MSG);

        //Verificamos credenciales
        var result = await _signInManager.CheckPasswordSignInAsync(user, dto.Password, false);

        if (result.Succeeded is false)
            throw new BadRequestException(LOGIN_ERROR_MSG);

        if (user.IsActive is false)
            throw new BadRequestException($"El usuario con email {dto.Email} está dado de baja");

        return await GetJwtToken(dto.Email);
    }

    public async Task MakeAdmin(ClaimDto dto)
    {
        var user = await _userManager.FindByEmailAsync(dto.Email)
            ?? throw new NotFoundException($"El usuario con email {dto.Email} no existe");

        var isAdmin = (await _userManager.GetClaimsAsync(user)).Any(x => x.Type == "admin");
        if (isAdmin)
            throw new BadRequestException($"El usuario {dto.Email} ya es administrador");

        await _userManager.AddClaimAsync(user, new Claim("admin", "true"));
    }

    public async Task RemoveAdmin(ClaimDto dto)
    {
        var user = await _userManager.FindByEmailAsync(dto.Email)
            ?? throw new NotFoundException($"El usuario con email {dto.Email} no existe");

        var isAdmin = (await _userManager.GetClaimsAsync(user)).Any(x => x.Type == "admin");
        if (isAdmin is false)
            throw new BadRequestException($"El usuario {dto.Email} no es administrador");

        //No permitimos quedarnos sin ningun administrador activo
        var admins = await _userManager.GetUsersForClaimAsync(new Claim("admin", "true"));
        if (admins.Count(x => x.IsActive) <= 1)
            throw new BadRequestException("No se puede quitar el último administrador");

        await _userManager.RemoveClaimAsync(user, new Claim("admin", "true"));
    }

    private async Task<AuthResponse> GetJwtToken(string email)
    {
        var user = await _userManager.FindByEmailAsync(email)
            ?? throw new BadRequestException($"El usuario con email {email} no existe");

        var claims = new List<Claim>
        {
            new Claim("email", email),
            new Claim("userID", user.Id.ToString())
        };
        var claimsDB = await _userManager.GetClaimsAsync(user);
        claims.AddRange(claimsDB);

        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_configuration["KEY_JWT"]!));
        var credentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);
        var expiration = DateTime.Now.AddHours(8);

        var securityKey = new JwtSecurityToken(
            issuer: null,
            audience: null,
            expires: expiration,
            signingCredentials: credentials,
            claims: claims
            );

        var generatedToken = new JwtSecurityTokenHandler().WriteToken(securityKey);

        return new AuthResponse(generatedToken, expiration);
    }
}