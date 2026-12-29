namespace Unova.Contracts.DTOs.Create;

public class ProfileUpdateDto
{
    [Required(ErrorMessageResourceType = typeof(ValidationTexts), ErrorMessageResourceName = nameof(ValidationTexts.Required))]
    [StringLength(25, ErrorMessageResourceType = typeof(ValidationTexts), ErrorMessageResourceName = nameof(ValidationTexts.MaxLength))]
    public string UserName { get; set; } = string.Empty;

    [Range(1, int.MaxValue, ErrorMessageResourceType = typeof(ValidationTexts), ErrorMessageResourceName = nameof(ValidationTexts.Select))]
    public int LanguageID { get; set; }
}
