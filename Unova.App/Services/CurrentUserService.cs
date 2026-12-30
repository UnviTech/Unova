using System.Security.Claims;

using Microsoft.AspNetCore.Http;

namespace Unova.App.Services;

public class CurrentUserService : ICurrentUserService
{
    private readonly IHttpContextAccessor _accessor;

    public CurrentUserService(IHttpContextAccessor accessor)
    {
        _accessor = accessor;
    }

    private ClaimsPrincipal User => _accessor.HttpContext?.User
        ?? throw new UnauthorizedAccessException(Texts.Get("Error.NotAuthenticated"));

    //El ID se lee del token, nunca del body de la peticion
    public int UserID => int.TryParse(User.FindFirstValue("userID"), out var ID)
        ? ID
        : throw new UnauthorizedAccessException(Texts.Get("Error.InvalidToken"));

    public bool IsAdmin => User.HasClaim(x => x.Type == "admin");
}
