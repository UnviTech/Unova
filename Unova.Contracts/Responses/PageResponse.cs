namespace Unova.Contracts.Responses;

public record PageResponse<T>(List<T> Items, int Total, int Page, int PageSize);
