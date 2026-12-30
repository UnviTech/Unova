using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Localization;

using MudBlazor;
using MudBlazor.Services;

using Unova.Contracts;
using Unova.Web.Components;
using Unova.Web.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddRazorComponents().AddInteractiveServerComponents();
builder.Services.AddMudServices(cfg =>
{
    cfg.SnackbarConfiguration.PositionClass = Defaults.Classes.Position.BottomRight;
});
builder.Services.AddTransient<MudLocalizer, SpanishMudLocalizer>();

var apiUrl = builder.Configuration["Api:BaseUrl"]
    ?? throw new InvalidOperationException("Falta la configuración Api:BaseUrl");
builder.Services.AddHttpClient(ApiClient.HTTP_CLIENT, cfg =>
{
    cfg.BaseAddress = new Uri(apiUrl);
    cfg.Timeout = TimeSpan.FromSeconds(30);
});
builder.Services.AddScoped<ApiClient>();
builder.Services.AddScoped<SessionService>();

//El JWT de la API viaja dentro de la cookie cifrada: el navegador nunca puede leerlo
builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(cfg =>
    {
        cfg.Cookie.Name = "unova.session";
        cfg.Cookie.HttpOnly = true;
        cfg.Cookie.SameSite = SameSiteMode.Lax;
        cfg.Cookie.SecurePolicy = builder.Environment.IsDevelopment()
            ? CookieSecurePolicy.SameAsRequest
            : CookieSecurePolicy.Always;
        cfg.LoginPath = "/login";
        cfg.AccessDeniedPath = "/sin-permiso";
        cfg.SlidingExpiration = false;
    });
builder.Services.AddAuthorizationBuilder()
    .AddPolicy("admin", policy => policy.RequireClaim("admin"));
builder.Services.AddCascadingAuthenticationState();

AppTime.Zone = TimeZoneInfo.FindSystemTimeZoneById(builder.Configuration["TimeZone"] ?? "Europe/Madrid");

var app = builder.Build();

if (app.Environment.IsDevelopment() is false)
{
    app.UseExceptionHandler("/error", createScopeForErrors: true);
    app.UseHsts();
}

app.UseStatusCodePagesWithReExecute("/no-encontrado", createScopeForStatusCodePages: true);
app.UseHttpsRedirection();
app.UseAuthentication();
app.UseRequestLocalization(cfg =>
{
    cfg.SetDefaultCulture(LanguageRules.CULTURES[0]).AddSupportedCultures(LanguageRules.CULTURES).AddSupportedUICultures(LanguageRules.CULTURES);

    //Primero el idioma del perfil y, sin sesion, el del navegador
    cfg.RequestCultureProviders =
    [
        new CustomRequestCultureProvider(context => Task.FromResult(
            context.User.FindFirst(SessionService.LANGUAGE_CLAIM)?.Value is { } language
                ? new ProviderCultureResult([language, LanguageRules.CULTURES[0]])
                : null)),
        new AcceptLanguageHeaderRequestCultureProvider { Options = cfg },
    ];
});
app.UseAuthorization();
app.UseAntiforgery();

app.MapStaticAssets();
app.MapSessionEndpoints();
app.MapExportEndpoints();
app.MapRazorComponents<App>().AddInteractiveServerRenderMode();

app.Run();
