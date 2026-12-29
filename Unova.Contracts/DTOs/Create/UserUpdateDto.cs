namespace Unova.Contracts.DTOs.Create;

//El email no se edita: identifica al usuario dentro del token
public class UserUpdateDto : ProfileUpdateDto
{
    [Required(ErrorMessageResourceType = typeof(ValidationTexts), ErrorMessageResourceName = nameof(ValidationTexts.Required))]
    [StringLength(9, ErrorMessageResourceType = typeof(ValidationTexts), ErrorMessageResourceName = nameof(ValidationTexts.MaxLength))]
    public string CIF { get; set; } = string.Empty;
}
