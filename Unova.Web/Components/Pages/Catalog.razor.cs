using Microsoft.AspNetCore.Components;

using Unova.Contracts.DTOs.Read;
using Unova.Web.Services;

namespace Unova.Web.Components.Pages;

public partial class Catalog
{
    private List<BookReadDto> books = [];
    private Dictionary<int, string> categories = [];
    private Dictionary<int, string> authors = [];
    private string? query;
    private int category;
    private int author;
    private bool onlyAvailable;
    private int page = 1;
    private int pageSize = 25;
    private (int?, int?) lastLink;

    [SupplyParameterFromQuery(Name = "categoria")] private int? CategoryLink { get; set; }
    [SupplyParameterFromQuery(Name = "autor")] private int? AuthorLink { get; set; }

    private List<BookReadDto> Results => books
        .Where(x => category == 0 || x.CategoryID == category)
        .Where(x => author == 0 || x.AuthorID == author)
        .Where(x => onlyAvailable is false || x.AvailableCopies > 0)
        .Where(x => TextSearch.Matches($"{x.Title} {x.AuthorName} {x.ISBN}", query))
        .ToList();

    private IEnumerable<BookReadDto> PageResults => Results.Skip((page - 1) * pageSize).Take(pageSize);
    private int PageCount => (int)Math.Ceiling(Results.Count / (double)pageSize);

    protected override void OnParametersSet()
    {
        if (lastLink == (CategoryLink, AuthorLink)) return;

        lastLink = (CategoryLink, AuthorLink);
        category = CategoryLink ?? 0;
        author = AuthorLink ?? 0;
        page = 1;
    }

    protected override async Task Load()
    {
        books = (await Api.List<BookReadDto>("api/books")).OrderBy(x => x.Title, StringComparer.CurrentCultureIgnoreCase).ToList();

        //Solo ofrecemos filtros que dan resultados
        categories = books.DistinctBy(x => x.CategoryID).ToDictionary(x => x.CategoryID, x => x.CategoryName ?? "");
        authors = books.DistinctBy(x => x.AuthorID).ToDictionary(x => x.AuthorID, x => x.AuthorName ?? "");
    }

    //Al cambiar un filtro volvemos a la primera pagina
    private void SearchBy(string? value) => (query, page) = (value, 1);
    private void FilterByCategory(int value) => (category, page) = (value, 1);
    private void FilterByAuthor(int value) => (author, page) = (value, 1);
    private void FilterByAvailable(bool value) => (onlyAvailable, page) = (value, 1);

    private void ChangePageSize(int value) => (pageSize, page) = (value, 1);

    private void Clear() => (query, category, author, onlyAvailable, page) = (null, 0, 0, false, 1);
}
