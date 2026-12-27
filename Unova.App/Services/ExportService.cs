using ClosedXML.Excel;
using System.Globalization;
using System.Text;
using Unova.Contracts.Responses;

namespace Unova.App.Services;

public class ExportService : IExportService
{
    private const string DATE_FORMAT = "dd/MM/yyyy";

    private readonly IBookService _books;
    private readonly ICopyService _copies;
    private readonly ILocationService _locations;
    private readonly ICategoryService _categories;
    private readonly IAuthorService _authors;

    public ExportService(IBookService books, ICopyService copies, ILocationService locations, ICategoryService categories, IAuthorService authors)
    {
        _books = books;
        _copies = copies;
        _locations = locations;
        _categories = categories;
        _authors = authors;
    }

    public async Task<ExportFile> ExportExcel(string entity)
    {
        var table = await GetTable(entity);

        using var workbook = new XLWorkbook();
        var sheet = workbook.AddWorksheet(table.Name);

        for (var column = 0; column < table.Headers.Length; column++)
            sheet.Cell(1, column + 1).Value = table.Headers[column];

        for (var row = 0; row < table.Rows.Count; row++)
            for (var column = 0; column < table.Headers.Length; column++)
            {
                var cell = sheet.Cell(row + 2, column + 1);
                var value = table.Rows[row][column];

                //Excel no admite fechas anteriores a 1900: esas van como texto
                cell.Value = XLCellValue.FromObject(value is DateTime { Year: < 1900 } old ? FormatDate(old) : value);
                if (cell.Value.IsDateTime)
                    cell.Style.DateFormat.Format = DATE_FORMAT;
            }

        sheet.Row(1).Style.Font.Bold = true;
        sheet.SheetView.FreezeRows(1);
        sheet.Range(1, 1, table.Rows.Count + 1, table.Headers.Length).SetAutoFilter();
        sheet.Columns().AdjustToContents(10d, 60d);

        using var stream = new MemoryStream();
        workbook.SaveAs(stream);
        return new ExportFile(stream.ToArray(), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", FileName(table, "xlsx"));
    }

    public async Task<ExportFile> ExportCsv(string entity)
    {
        var table = await GetTable(entity);
        var csv = new StringBuilder();

        foreach (var row in table.Rows.Prepend(table.Headers))
            csv.Append(string.Join(';', row.Select(ToCsvField))).Append("\r\n");

        //Con el BOM y el punto y coma, Excel en español lo abre directamente
        byte[] content = [.. Encoding.UTF8.Preamble, .. Encoding.UTF8.GetBytes(csv.ToString())];
        return new ExportFile(content, "text/csv", FileName(table, "csv"));
    }

    private async Task<Table> GetTable(string entity) => entity switch
    {
        "books" => Build("Libros", await _books.GetAll(),
            ("ISBN", x => x.ISBN), ("Título", x => x.Title), ("ID de autor", x => x.AuthorID), ("Autor", x => x.AuthorName),
            ("ID de categoría", x => x.CategoryID), ("Categoría", x => x.CategoryName), ("Fecha de publicación", x => x.PublicationAt), ("Stock", x => x.Stock),
            ("Ejemplares", x => x.TotalCopies), ("Disponibles", x => x.AvailableCopies), ("Sinopsis", x => x.Synopsis)),
        "copies" => Build("Ejemplares", await _copies.GetAll(),
            ("Código", x => x.Code), ("ID de libro", x => x.BookID), ("Título", x => x.BookTitle),
            ("ID de ubicación", x => x.LocationID), ("Ubicación", x => x.LocationName), ("Reservado", x => YesNo(x.IsReserved))),
        "locations" => Build("Ubicaciones", await _locations.GetAll(),
            ("Código", x => x.Code), ("Pasillo", x => x.Aisle), ("Estantería", x => x.Shelf), ("Columna", x => x.Column),
            ("Límite", x => x.Limit), ("Ejemplares", x => x.CopiesCount)),
        "categories" => Build("Categorías", await _categories.GetAll(),
            ("Nombre", x => x.Name), ("Libros", x => x.BooksCount)),
        "authors" => Build("Autores", await _authors.GetAll(),
            ("Código", x => x.Code), ("Nombre", x => x.FirstName), ("Apellidos", x => x.LastName), ("Libros", x => x.BooksCount)),
        _ => throw new BadRequestException($"No se puede exportar '{entity}'"),
    };

    private static Table Build<T>(string name, IEnumerable<T> items, params (string Header, Func<T, object?> Value)[] columns) where T : UnovaDTO =>
        new(name,
            ["ID", .. columns.Select(x => x.Header), "Activo"],
            items.Select(item => (object?[])[item.ID, .. columns.Select(x => x.Value(item)), YesNo(item.IsActive)]).ToList());

    private static string ToCsvField(object? value)
    {
        var text = value is DateTime date
            ? FormatDate(date)
            : Convert.ToString(value, CultureInfo.InvariantCulture) ?? "";

        //Evita que Excel ejecute como formula un texto escrito por un usuario
        if (value is string && text is ['=' or '+' or '-' or '@' or '\t' or '\r', ..])
            text = $"'{text}";

        return text.AsSpan().IndexOfAny(";\"\r\n") >= 0 ? $"\"{text.Replace("\"", "\"\"")}\"" : text;
    }

    private static string FormatDate(DateTime date) => date.ToString(DATE_FORMAT, CultureInfo.InvariantCulture);

    private static string YesNo(bool value) => value ? "Sí" : "No";

    private static string FileName(Table table, string extension) => $"unova-{table.Name.ToLowerInvariant()}-{DateTime.UtcNow:yyyy-MM-dd}.{extension}";

    private record Table(string Name, string[] Headers, List<object?[]> Rows);
}
