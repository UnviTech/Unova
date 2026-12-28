using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

using Unova.API.Controllers.Common;
using Unova.App.Contracts;
using Unova.Contracts.Responses;

namespace Unova.API.Controllers;

[Route("api/export")]
[Authorize(Policy = "admin")]
public class ExportController : UnovaController
{
    private readonly IExportService _exportService;

    public ExportController(IExportService exportService)
    {
        _exportService = exportService;
    }

    [HttpGet("excel/{entity}")]
    public async Task<IActionResult> ExportExcel([FromRoute] string entity) =>
        Download(await _exportService.ExportExcel(entity));

    [HttpGet("csv/{entity}")]
    public async Task<IActionResult> ExportCsv([FromRoute] string entity) =>
        Download(await _exportService.ExportCsv(entity));

    private FileContentResult Download(ExportFile file) => File(file.Content, file.ContentType, file.Name);
}
