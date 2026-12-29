namespace Unova.Contracts.DTOs.Common;

public class PageQuery
{
    [Range(1, 1_000_000, ErrorMessageResourceType = typeof(ValidationTexts), ErrorMessageResourceName = nameof(ValidationTexts.Page))]
    public int Page { get; set; } = 1;

    [Range(1, 100, ErrorMessageResourceType = typeof(ValidationTexts), ErrorMessageResourceName = nameof(ValidationTexts.PageSize))]
    public int PageSize { get; set; } = 25;
}
