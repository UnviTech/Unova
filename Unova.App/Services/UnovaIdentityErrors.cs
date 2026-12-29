using Microsoft.AspNetCore.Identity;

namespace Unova.App.Services;

//Los mensajes de Identity llegan al usuario final
public class UnovaIdentityErrors : IdentityErrorDescriber
{
    private static IdentityError Error(string code, params object?[] values) =>
        new() { Code = code, Description = Texts.Get($"Identity.{code}", values) };

    public override IdentityError DuplicateUserName(string userName) =>
        Error(nameof(DuplicateUserName), userName);

    public override IdentityError InvalidUserName(string? userName) =>
        Error(nameof(InvalidUserName), userName);

    public override IdentityError PasswordTooShort(int length) =>
        Error(nameof(PasswordTooShort), length);

    public override IdentityError PasswordRequiresDigit() =>
        Error(nameof(PasswordRequiresDigit));

    public override IdentityError PasswordRequiresLower() =>
        Error(nameof(PasswordRequiresLower));

    public override IdentityError PasswordRequiresUpper() =>
        Error(nameof(PasswordRequiresUpper));

    public override IdentityError PasswordRequiresNonAlphanumeric() =>
        Error(nameof(PasswordRequiresNonAlphanumeric));
}
