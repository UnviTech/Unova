namespace Unova.Contracts.DTOs.Create;

public class LanguageCreateDto
{
    [Required(ErrorMessageResourceType = typeof(ValidationTexts), ErrorMessageResourceName = nameof(ValidationTexts.Required))]
    [StringLength(5, ErrorMessageResourceType = typeof(ValidationTexts), ErrorMessageResourceName = nameof(ValidationTexts.MaxLength))]
    public string Iso639Code { get; set; } = string.Empty;
    [Required(ErrorMessageResourceType = typeof(ValidationTexts), ErrorMessageResourceName = nameof(ValidationTexts.Required))]
    [StringLength(55, ErrorMessageResourceType = typeof(ValidationTexts), ErrorMessageResourceName = nameof(ValidationTexts.MaxLength))]
    public string Name { get; set; } = string.Empty;
}
