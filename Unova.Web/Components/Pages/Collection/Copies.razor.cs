using Microsoft.AspNetCore.Components;

using Unova.Contracts;
using Unova.Contracts.DTOs.Read;
using Unova.Web.Services;

namespace Unova.Web.Components.Pages.Collection;

public partial class Copies
{
    [Inject] private ApiClient Api { get; set; } = default!;

    private Dictionary<int, string> States => new() { [1] = Texts.Get("Copy.Available"), [2] = Texts.Get("Copy.Reserved"), [3] = Texts.Get("Copy.NotForLoan") };

    private int state;
    private Dictionary<int, string> books = [];
    private Dictionary<int, string> locations = [];

    private static int State(CopyReadDto x) => x.IsActive is false ? 3 : x.IsReserved ? 2 : 1;

    private static string StateKind(CopyReadDto x) => State(x) switch { 1 => "ok", 2 => "warn", _ => "off" };

    private async Task LoadLookups()
    {
        books = (await Api.List<BookReadDto>("api/books")).ToDictionary(x => x.ID, x => $"{x.Title} ({x.ISBN})");
        locations = (await Api.List<LocationReadDto>("api/locations"))
            .ToDictionary(x => x.ID, x => Texts.Get("Copies.LocationOption", x.Code, x.Location, x.CopiesCount, x.Limit));
    }
}
