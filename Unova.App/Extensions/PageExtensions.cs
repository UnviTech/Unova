namespace Unova.App.Extensions;

public static class PageExtensions
{
    //Primero lo mas reciente. Sin un orden fijo, un registro podria repetirse o faltar entre paginas
    public static async Task<PageResponse<T>> ToPage<T>(this IQueryable<T> items, PageQuery query) where T : UnovaDTO
    {
        var total = await items.CountAsync();
        var page = await items
            .OrderByDescending(x => x.ID)
            .Skip((query.Page - 1) * query.PageSize)
            .Take(query.PageSize)
            .ToListAsync();

        return new(page, total, query.Page, query.PageSize);
    }
}
