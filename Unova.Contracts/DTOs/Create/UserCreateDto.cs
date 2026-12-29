namespace Unova.Contracts.DTOs.Create;

public class UserCreateDto
{
    [Required(ErrorMessageResourceType = typeof(ValidationTexts), ErrorMessageResourceName = nameof(ValidationTexts.Required))]
    [EmailAddress(ErrorMessageResourceType = typeof(ValidationTexts), ErrorMessageResourceName = nameof(ValidationTexts.Email))]
    public string Email { get; set; } = string.Empty;
    [Required(ErrorMessageResourceType = typeof(ValidationTexts), ErrorMessageResourceName = nameof(ValidationTexts.Required))]
    [StringLength(9, ErrorMessageResourceType = typeof(ValidationTexts), ErrorMessageResourceName = nameof(ValidationTexts.MaxLength))]
    public string CIF { get; set; } = string.Empty;
    [Required(ErrorMessageResourceType = typeof(ValidationTexts), ErrorMessageResourceName = nameof(ValidationTexts.Required))]
    public string Password { get; set; } = string.Empty;
    [Required(ErrorMessageResourceType = typeof(ValidationTexts), ErrorMessageResourceName = nameof(ValidationTexts.Required))]
    [StringLength(25, ErrorMessageResourceType = typeof(ValidationTexts), ErrorMessageResourceName = nameof(ValidationTexts.MaxLength))]
    public string UserName { get; set; } = string.Empty;

    [Range(1, int.MaxValue, ErrorMessageResourceType = typeof(ValidationTexts), ErrorMessageResourceName = nameof(ValidationTexts.Select))]
    public int LanguageID { get; set; }
}
