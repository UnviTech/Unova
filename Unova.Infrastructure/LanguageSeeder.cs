using System.Text.Json;

namespace Unova.Infrastructure;

//Añade los idiomas de Seed/languages.json que falten
internal static class LanguageSeeder
{
    private record LanguageSeed(string Code, string Name);

    public static void Seed(DbContext context)
    {
        using var stream = typeof(LanguageSeeder).Assembly.GetManifestResourceStream("Unova.Infrastructure.Seed.languages.json")!;
        var languages = JsonSerializer.Deserialize<List<LanguageSeed>>(stream, JsonSerializerOptions.Web)!;
        var existing = context.Set<Language>().Select(x => x.Iso639Code).ToHashSet(StringComparer.OrdinalIgnoreCase);

        context.AddRange(languages
            .Where(x => existing.Contains(x.Code) is false)
            .Select(x => new Language { Iso639Code = x.Code, Name = x.Name }));
        context.SaveChanges();
    }
}
