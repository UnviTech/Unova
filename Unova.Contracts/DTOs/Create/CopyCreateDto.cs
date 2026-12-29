namespace Unova.Contracts.DTOs.Create;

public class CopyCreateDto
{
    [Required(ErrorMessageResourceType = typeof(ValidationTexts), ErrorMessageResourceName = nameof(ValidationTexts.Required))]
    [StringLength(50, ErrorMessageResourceType = typeof(ValidationTexts), ErrorMessageResourceName = nameof(ValidationTexts.MaxLength))]
    public string Code { get; set; } = string.Empty;

    [Range(1, int.MaxValue, ErrorMessageResourceType = typeof(ValidationTexts), ErrorMessageResourceName = nameof(ValidationTexts.Select))]
    public int BookID { get; set; }
    [Range(1, int.MaxValue, ErrorMessageResourceType = typeof(ValidationTexts), ErrorMessageResourceName = nameof(ValidationTexts.Select))]
    public int LocationID { get; set; }
}
