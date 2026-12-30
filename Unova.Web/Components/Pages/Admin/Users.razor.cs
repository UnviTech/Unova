using Microsoft.AspNetCore.Components;

using MudBlazor;

using Unova.Contracts;
using Unova.Contracts.DTOs.Auth;
using Unova.Contracts.DTOs.Read;
using Unova.Web.Components.Shared;
using Unova.Web.Services;

namespace Unova.Web.Components.Pages.Admin;

public partial class Users
{
    [Inject] private ApiClient Api { get; set; } = default!;
    [Inject] private ISnackbar Snackbar { get; set; } = default!;
    [Inject] private IDialogService Dialogs { get; set; } = default!;

    private Dictionary<int, string> States => new() { [1] = Texts.Get("Field.Active"), [2] = Texts.Get("Users.Inactive") };

    private CrudPage<UserReadDto, UserForm> crud = default!;
    private Dictionary<int, string> languages = [];
    private int state;

    private async Task LoadLookups() =>
        languages = (await Api.List<LanguageReadDto>("api/languages")).ToDictionary(x => x.ID, x => x.Name);

    private Task MakeAdmin(UserReadDto user) => Act(
        Texts.Get("Users.MakeAdminConfirm", user.UserName),
        Texts.Get("Users.MakeAdminNote"),
        Texts.Get("Users.MakeAdmin"),
        () => Api.Post("api/auth/admin/add", new ClaimDto { Email = user.Email }),
        Texts.Get("Users.MakeAdminOk", user.UserName));

    private Task RemoveAdmin(UserReadDto user) => Act(
        Texts.Get("Users.RemoveAdminConfirm", user.UserName),
        Texts.Get("Users.RemoveAdminNote"),
        Texts.Get("Users.RemoveAdminYes"),
        () => Api.Post("api/auth/admin/remove", new ClaimDto { Email = user.Email }),
        Texts.Get("Users.RemoveAdminOk", user.UserName));

    private Task Deactivate(UserReadDto user) => Act(
        Texts.Get("Users.DeactivateConfirm", user.UserName),
        Texts.Get("Users.DeactivateNote"),
        Texts.Get("Users.Deactivate"),
        () => Api.Delete($"api/users/{user.ID}"),
        Texts.Get("Users.DeactivateOk", user.UserName));

    private Task Reactivate(UserReadDto user) => Act(
        Texts.Get("Users.ReactivateConfirm", user.UserName),
        Texts.Get("Users.ReactivateNote"),
        Texts.Get("Users.Reactivate"),
        () => Api.Post($"api/users/reactivate/{user.ID}"),
        Texts.Get("Users.ReactivateOk", user.UserName));

    private async Task Act(string title, string text, string yes, Func<Task> action, string success)
    {
        if (await Dialogs.ShowMessageBoxAsync(title, text, yesText: yes, cancelText: Texts.Get("Common.Back")) is not true) return;

        try
        {
            await action();
            Snackbar.Add(success, Severity.Success);
        }
        catch (ApiException ex)
        {
            Snackbar.Add(ex.Message, Severity.Error);
        }
        await crud.Refresh();
    }
}
