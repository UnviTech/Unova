using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Authorization;

using MudBlazor;

using Unova.Contracts;
using Unova.Web.Services;

namespace Unova.Web.Components.Shared;

public partial class CrudPage<T, TForm>
{
    [Inject] private NavigationManager Navigation { get; set; } = default!;

    [CascadingParameter] private Task<AuthenticationState> Authentication { get; set; } = default!;

    //Sin rol admin el listado es de solo lectura, igual que en la API
    private bool isAdmin;
    private MudDataGrid<T>? grid;
    private string? gridError;
    private string? query;
    private int lastFilterValue;

    private bool IsFiltered => string.IsNullOrWhiteSpace(query) is false || FilterValue is not 0;

    [Parameter, EditorRequired] public string Title { get; set; } = "";
    [Parameter] public string? Text { get; set; }
    [Parameter, EditorRequired] public string Endpoint { get; set; } = "";
    [Parameter] public string? NewText { get; set; }
    [Parameter] public string? EditText { get; set; }
    [Parameter] public string? EmptyText { get; set; }
    [Parameter, EditorRequired] public RenderFragment Columns { get; set; } = default!;
    [Parameter] public RenderFragment? Filters { get; set; }
    [Parameter] public RenderFragment<T>? RowActions { get; set; }
    [Parameter] public RenderFragment<FormContext<TForm>>? Fields { get; set; }

    //Como se nombra un registro en los mensajes
    [Parameter, EditorRequired] public Func<T, string> Name { get; set; } = default!;
    [Parameter] public Func<T, string>? SearchText { get; set; }
    [Parameter] public Func<T, bool>? Filter { get; set; }

    //Opcion elegida en Filters. Al cambiar, el listado vuelve a la primera pagina. El 0 es sin filtro
    [Parameter] public int FilterValue { get; set; }
    [Parameter] public Func<TForm>? NewForm { get; set; }
    [Parameter] public Func<T, TForm>? ToForm { get; set; }
    [Parameter] public Func<FormContext<TForm>, object>? ToBody { get; set; }
    [Parameter] public Func<Task>? LoadLookups { get; set; }
    [Parameter] public bool CanDelete { get; set; } = true;
    [Parameter] public string? DeleteNote { get; set; }

    //Entidad de api/export. Sin ella no se muestra el boton
    [Parameter] public string? ExportEntity { get; set; }

    protected override async Task Load()
    {
        isAdmin = (await Authentication).User.HasClaim(x => x.Type == "admin");

        if (LoadLookups is not null)
            await LoadLookups();
    }

    protected override async Task OnParametersSetAsync()
    {
        if (lastFilterValue == FilterValue) return;

        lastFilterValue = FilterValue;
        await FirstPage();
    }

    private async Task<GridData<T>> LoadPage(GridState<T> state, CancellationToken token)
    {
        GridData<T> data;
        string? error = null;
        try
        {
            data = await ReadPage(state);
        }
        catch (ApiException ex)
        {
            data = new() { Items = [], TotalItems = 0 };
            error = ex.Message;
        }

        //Una carga mas reciente ya se ocupa del mensaje
        if (token.IsCancellationRequested is false)
            gridError = error;
        return data;
    }

    private async Task<GridData<T>> ReadPage(GridState<T> state)
    {
        var sort = state.SortDefinitions.FirstOrDefault();
        if (IsFiltered is false && sort is null)
        {
            var page = await Api.Page<T>(Endpoint, state.Page + 1, state.PageSize);
            return new() { Items = page.Items, TotalItems = page.Total };
        }

        //La API solo pagina: para buscar, filtrar u ordenar hace falta el listado completo
        var items = (await Api.List<T>(Endpoint)).Where(Visible).OrderByDescending(x => x.ID).ToList();
        if (sort is not null)
            items = (sort.Descending ? items.OrderByDescending(sort.SortFunc, sort.Comparer) : items.OrderBy(sort.SortFunc, sort.Comparer)).ToList();

        return new() { Items = items.Skip(state.Page * state.PageSize).Take(state.PageSize), TotalItems = items.Count };
    }

    private Task SearchBy(string? value)
    {
        query = value;
        return FirstPage();
    }

    private async Task FirstPage()
    {
        if (grid is null) return;

        //Cambiar de pagina ya recarga los datos
        if (grid.CurrentPage > 0)
            grid.NavigateTo(Page.First);
        else
            await grid.ReloadServerData();
    }

    public async Task Refresh()
    {
        await Reload();
        StateHasChanged();
        if (grid is not null && Error is null)
            await grid.ReloadServerData();
    }

    private bool Visible(T item) =>
        (Filter?.Invoke(item) ?? true) && TextSearch.Matches(SearchText?.Invoke(item) ?? Name(item), query);

    private async Task Open(T? item)
    {
        var form = new FormContext<TForm>(item is null ? NewForm!() : ToForm!(item), item is null);
        var parameters = new DialogParameters<FormDialog<TForm>>
        {
            { x => x.Form, form },
            { x => x.Fields, Fields! },
            { x => x.Save, model => Save(item, form) },
        };
        var dialog = await Dialogs.ShowAsync<FormDialog<TForm>>(item is null ? NewText : EditText, parameters);

        if (await dialog.Result is { Canceled: false })
        {
            Snackbar.Add(Texts.Get("Common.Saved"), Severity.Success);
            await Refresh();
        }
    }

    private Task Save(T? item, FormContext<TForm> form)
    {
        var body = ToBody?.Invoke(form) ?? form.Model;
        return item is null ? Api.Post(Endpoint, body) : Api.Put($"{Endpoint}/{item.ID}", body);
    }

    //El navegador descarga el archivo sin salir de la pagina
    private void Export(string format) => Navigation.NavigateTo($"/exportar/{format}/{ExportEntity}", forceLoad: true);

    private async Task Delete(T item)
    {
        if (await Confirm(Texts.Get("Common.DeleteConfirm", Name(item)), DeleteNote ?? Texts.Get("Common.DeleteNote"), Texts.Get("Common.Delete"))
            && await Run(() => Api.Delete($"{Endpoint}/{item.ID}"), Texts.Get("Common.Deleted")))
            await Refresh();
    }
}
