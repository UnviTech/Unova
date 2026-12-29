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
        "books" => Build("Books.Title", await _books.GetAll(),
            ("Field.ISBN", x => x.ISBN), ("Field.Title", x => x.Title), ("Export.AuthorID", x => x.AuthorID), ("Field.Author", x => x.AuthorName),
            ("Export.CategoryID", x => x.CategoryID), ("Field.Category", x => x.CategoryName), ("Field.PublicationDate", x => x.PublicationAt), ("Field.Stock", x => x.Stock),
            ("Copies.Title", x => x.TotalCopies), ("Field.Available", x => x.AvailableCopies), ("Field.Synopsis", x => x.Synopsis)),
        "copies" => Build("Copies.Title", await _copies.GetAll(),
            ("Field.Code", x => x.Code), ("Export.BookID", x => x.BookID), ("Field.Title", x => x.BookTitle),
            ("Export.LocationID", x => x.LocationID), ("Field.Location", x => x.LocationName), ("Copy.Reserved", x => YesNo(x.IsReserved))),
        "locations" => Build("Locations.Title", await _locations.GetAll(),
            ("Field.Code", x => x.Code), ("Field.Aisle", x => x.Aisle), ("Field.Shelf", x => x.Shelf), ("Field.Column", x => x.Column),
            ("Field.Limit", x => x.Limit), ("Copies.Title", x => x.CopiesCount)),
        "categories" => Build("Categories.Title", await _categories.GetAll(),
            ("Field.Name", x => x.Name), ("Books.Title", x => x.BooksCount)),
        "authors" => Build("Authors.Title", await _authors.GetAll(),
            ("Field.Code", x => x.Code), ("Field.FirstName", x => x.FirstName), ("Field.LastName", x => x.LastName), ("Books.Title", x => x.BooksCount)),
        _ => throw new BadRequestException(Texts.Get("Error.ExportUnknown", entity)),
    };

    private static Table Build<T>(string name, IEnumerable<T> items, params (string Header, Func<T, object?> Value)[] columns) where T : UnovaDTO =>
        new(Texts.Get(name),
            ["ID", .. columns.Select(x => Texts.Get(x.Header)), Texts.Get("Field.Active")],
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

    private static string YesNo(bool value) => Texts.Get(value ? "Common.Yes" : "Common.No");

    private static string FileName(Table table, string extension) => $"unova-{table.Name.ToLowerInvariant()}-{DateTime.UtcNow:yyyy-MM-dd}.{extension}";

    private record Table(string Name, string[] Headers, List<object?[]> Rows);
}
