namespace Unova.Infrastructure;

//Carga los datos iniciales al crear o migrar la base de datos
public static class DatabaseSeeder
{
    public static DbContextOptionsBuilder UseUnovaSeeding(this DbContextOptionsBuilder options, string? adminEmail, string? adminPassword) => options
        .UseSeeding((context, _) => Seed(context, adminEmail, adminPassword))
        //EF usa esta variante con MigrateAsync, y la sincrona con Migrate y dotnet ef
        .UseAsyncSeeding((context, _, _) =>
        {
            Seed(context, adminEmail, adminPassword);
            return Task.CompletedTask;
        });

    //Los idiomas van primero: el administrador necesita uno
    private static void Seed(DbContext context, string? adminEmail, string? adminPassword)
    {
        LanguageSeeder.Seed(context);
        AdminSeeder.Seed(context, adminEmail, adminPassword);
    }
}
