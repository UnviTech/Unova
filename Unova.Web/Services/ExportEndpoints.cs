using System.Globalization;
using System.Net;
using System.Net.Http.Headers;

namespace Unova.Web.Services;

public static class ExportEndpoints
{
    //El navegador no tiene el JWT, asi que la descarga pasa por aqui
    public static void MapExportEndpoints(this WebApplication app)
    {
        app.MapGet("/exportar/{format}/{entity}", (HttpContext context, IHttpClientFactory factory, string format, string entity) =>
            Download(context, factory, $"api/export/{Uri.EscapeDataString(format)}/{Uri.EscapeDataString(entity)}")).RequireAuthorization("admin");
    }

    private static async Task<IResult> Download(HttpContext context, IHttpClientFactory factory, string path)
    {
        using var request = new HttpRequestMessage(HttpMethod.Get, path);
        request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", context.User.FindFirst(SessionService.TOKEN_CLAIM)?.Value);

        //El archivo lleva los titulos de las columnas en el idioma del usuario
        request.Headers.AcceptLanguage.TryParseAdd(CultureInfo.CurrentUICulture.Name);

        try
        {
            using var response = await factory.CreateClient(ApiClient.HTTP_CLIENT).SendAsync(request, context.RequestAborted);

            if (response.StatusCode == HttpStatusCode.Unauthorized)
                return Results.LocalRedirect("/account/expired");

            if (response.StatusCode == HttpStatusCode.Forbidden)
                return Results.LocalRedirect("/sin-permiso");

            response.EnsureSuccessStatusCode();

            var headers = response.Content.Headers;
            return Results.File(await response.Content.ReadAsByteArrayAsync(), headers.ContentType?.ToString(), headers.ContentDisposition?.FileNameStar);
        }
        catch (Exception ex) when (ex is HttpRequestException or TaskCanceledException)
        {
            context.RequestServices.GetRequiredService<ILoggerFactory>().CreateLogger(nameof(ExportEndpoints))
                .LogError(ex, "No se pudo exportar {Path}", path);
            return Results.LocalRedirect("/error");
        }
    }
}
