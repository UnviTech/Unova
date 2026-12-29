namespace Unova.Contracts.DTOs.Common;

public class PageQuery
{
    [Range(1, 1_000_000, ErrorMessage = "La página debe estar entre {1} y {2}")]
    public int Page { get; set; } = 1;

    [Range(1, 100, ErrorMessage = "El tamaño de página debe estar entre {1} y {2}")]
    public int PageSize { get; set; } = 25;
}
