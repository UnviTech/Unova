using Unova.Contracts.Responses;

namespace Unova.App.Contracts;

public interface IExportService
{
    Task<ExportFile> ExportExcel(string entity);
    Task<ExportFile> ExportCsv(string entity);
}
