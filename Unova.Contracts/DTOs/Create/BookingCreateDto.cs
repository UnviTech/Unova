namespace Unova.Contracts.DTOs.Create;

public class BookingCreateDto
{
    public DateTime? StartTime { get; set; }

    [Range(1, int.MaxValue, ErrorMessageResourceType = typeof(ValidationTexts), ErrorMessageResourceName = nameof(ValidationTexts.Select))]
    public int CopyID { get; set; }
}
