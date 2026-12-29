namespace Unova.Contracts.DTOs.Create;

public class InventoryCreateDto
{
    [StringLength(2000, ErrorMessageResourceType = typeof(ValidationTexts), ErrorMessageResourceName = nameof(ValidationTexts.MaxLength))]
    public string? Observations { get; set; }

    [Range(1, int.MaxValue, ErrorMessageResourceType = typeof(ValidationTexts), ErrorMessageResourceName = nameof(ValidationTexts.Select))]
    public int BookID { get; set; }
}
