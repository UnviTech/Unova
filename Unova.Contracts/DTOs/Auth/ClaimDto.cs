namespace Unova.Contracts.DTOs.Auth;

public class ClaimDto
{
    [Required(ErrorMessageResourceType = typeof(ValidationTexts), ErrorMessageResourceName = nameof(ValidationTexts.Required))]
    [EmailAddress(ErrorMessageResourceType = typeof(ValidationTexts), ErrorMessageResourceName = nameof(ValidationTexts.Email))]
    public string Email { get; set; } = string.Empty;
}
