# Pautas para agentes en Unova

Gestión de bibliotecas: API REST en ASP.NET Core y web en Blazor, sobre .NET 10 y SQL Server. El modelo de datos, los endpoints y la puesta en marcha están en `README.md`.

## Comunicación

- Responde siempre en español, de forma clara y directa.
- Los textos que ve el usuario no se escriben en el código: van en `Unova.Contracts/Resources`, en español (`Texts.resx`) y en inglés (`Texts.en.resx`), y se leen con `Texts.Get`.
- Escribe en español los comentarios, los commits y la documentación. Los nombres de clases, métodos y variables van en inglés.
- Si una petición es ambigua y la respuesta cambia el resultado, pregunta antes de programar.
- Si te piden un plan, no toques el código hasta que lo aprueben.
- Di qué has comprobado y qué no. No des por probado algo que solo has compilado.

## Arquitectura

| Proyecto | Contiene | Depende de |
|---|---|---|
| `Unova.Domain` | Entidades, enums y excepciones | — |
| `Unova.Contracts` | DTOs, respuestas y reglas compartidas por la API y la web | — |
| `Unova.Infrastructure` | `UnovaDbContext`, configuraciones y migraciones | Domain |
| `Unova.App` | Servicios, interfaces, perfiles de AutoMapper y tareas en segundo plano | Contracts, Infrastructure, Domain |
| `Unova.API` | Controladores, middleware y `Program.cs` | App, Infrastructure, Domain |
| `Unova.Web` | Frontend Blazor Interactive Server con MudBlazor | Contracts |

- `Unova.Web` solo habla con la API por HTTP. No debe referenciar App, Infrastructure ni Domain.
- La lógica de negocio va en los servicios, no en los controladores ni en los componentes.

## Backend

- **Controladores:** heredan de `UnovaController`, que ya exige autenticación. Solo delegan en el servicio y devuelven la respuesta HTTP.
- **Servicios:** cada uno tiene su interfaz en `Unova.App/Contracts` y se registra en `Unova.API/Program.cs`. Reutiliza `IUnovaContract` e `IUnovaEditable`.
- **DTOs:** no devuelvas entidades. Usa `Create`, `Read` y `Detail`, con validaciones por atributos y mensajes de `ValidationTexts`.
- **Mapeos:** hereda de `UnovaProfile`. Los campos calculados van en `ConfigureRead`, para que `ProjectTo` los traduzca a SQL.
- **Consultas:** asíncronas y, si son de lectura, con `AsNoTracking()` y `ProjectTo`. Evita las consultas dentro de bucles.
- **Errores:** lanza `BadRequestException`, `NotFoundException` o `ForbiddenException`. `UnovaCatchMiddleware` las convierte en respuesta; no captures excepciones en los controladores.
- **Borrados:** comprueba antes las relaciones y devuelve un mensaje claro. Los usuarios no se borran, se dan de baja con `IsActive`.
- **Fechas:** guarda en UTC con `DateTime.UtcNow` y actualiza `UpdatedAt` al editar.

## Base de datos

- Configura las entidades con Fluent API en `Unova.Infrastructure/Configurations`, no con atributos.
- Todo cambio del modelo necesita una migración con un nombre descriptivo. No edites migraciones ya existentes:

```bash
dotnet ef migrations add <Nombre> --project Unova.Infrastructure --startup-project Unova.API
```

- No apliques migraciones, borres datos ni recrees la base de datos sin permiso.

## Frontend

- Usa code-behind: el marcado en `.razor` y la lógica en `.razor.cs`.
- Accede a la API solo con `ApiClient`. Los fallos llegan como `ApiException`, con un mensaje listo para mostrar.
- Las páginas que cargan datos heredan de `ApiComponent` y usan `PageState`, `Run` y `Confirm`. Los mantenimientos usan `CrudPage`.
- Antes de crear un componente, busca uno en `Components/Shared`. Usa MudBlazor y las variables de tema en lugar de colores fijos.
- Muestra las fechas en la zona horaria de la biblioteca con `AppTime`.
- Las rutas van en español. Cuida la accesibilidad (`aria-label`, etiquetas) y la vista en móvil.

## Seguridad

- Protege las acciones de administración con `[Authorize(Policy = "admin")]` en la API. Ocultar un botón en la web no es protección.
- Aplica el mismo permiso en los dos lados: API y web.
- Obtén el usuario actual de `ICurrentUserService`, nunca de un dato enviado por el cliente.
- El JWT viaja en la cookie cifrada: no lo expongas al navegador ni lo escribas en los logs.
- No subas claves, contraseñas ni cadenas de conexión. Usa user-secrets en local y variables de entorno en producción.

## Estilo de código

- Sigue el estilo del archivo que edites y haz cambios pequeños, centrados en lo pedido.
- Namespaces con ámbito de archivo, `Nullable` activado, campos privados inyectados con `_camelCase` en el backend e `ID` en mayúsculas en las propiedades.
- En las condiciones, usa `is`, `is not`, `and` y `or` siempre que se pueda: `isActive is false` en lugar de `!isActive`, `user is not null`, `status is not EBookingStatus.Active`, `size is 25 or 50 or 100`.
- `==` se puede usar para comparar con un valor. Mantén `&&`, `||` y `!` solo cuando sean necesarios: al combinar condiciones sobre valores distintos, al comparar con valores que no son constantes, al invertir un valor (`open = !open`) y en las expresiones que EF Core y AutoMapper traducen a SQL, que no admiten patrones.
- Comenta solo el porqué de lo que no sea evidente, con el formato `//Comentario`. No uses `#region`.
- No dupliques lógica, no dejes código muerto y no añadas paquetes NuGet sin consultarlo.

## Comprobación

- Compila antes de terminar, sin errores ni avisos nuevos:

```bash
dotnet build Unova.slnx
```

- Todavía no hay tests automáticos: prueba a mano el flujo afectado. Si cambian los permisos, prueba sin sesión, como usuario y como admin.
- Para arrancar, cada proceso en su terminal:

```bash
dotnet run --project Unova.API --launch-profile http   # http://localhost:6600 (Scalar en /scalar)
dotnet run --project Unova.Web --launch-profile http   # http://localhost:6700
```

- Actualiza `README.md` si cambian los endpoints, los permisos, la configuración o las funcionalidades.

## Git

- No hagas commit ni push si no te lo piden.
- Mensajes en español con el formato `Tipo: Descripción`. Tipos: `Development`, `Improvement`, `Fix`, `Refactor`, `Migration` e `Internal`.
- Un commit por cambio lógico. Revisa el diff antes para no incluir secretos ni archivos ajenos.
