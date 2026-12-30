using System.Security.Claims;
using System.Text;

using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Localization;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;

using Scalar.AspNetCore;

using Unova.API.Middlewares;
using Unova.App.BackgroundServices;
using Unova.App.Contracts;
using Unova.App.MappingProfiles.Common;
using Unova.App.Services;
using Unova.Contracts;
using Unova.Domain.Entities;
using Unova.Infrastructure;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddOpenApi();

string sCS = builder.Configuration.GetConnectionString("UNOVA_CS")!;
builder.Services.AddDbContext<UnovaDbContext>(cfg => cfg
    .UseSqlServer(sCS)
    .UseUnovaSeeding(builder.Configuration["ADMIN_EMAIL"], builder.Configuration["ADMIN_PASSWORD"]));

builder.Services.AddScoped<IAuthService, AuthService>();
builder.Services.AddScoped<ICategoryService, CategoryService>();
builder.Services.AddScoped<IAuthorService, AuthorService>();
builder.Services.AddScoped<ILocationService, LocationService>();
builder.Services.AddScoped<IUserService, UserService>();
builder.Services.AddScoped<IBookService, BookService>();
builder.Services.AddScoped<IBookingService, BookingService>();
builder.Services.AddScoped<IAddressService, AddressService>();
builder.Services.AddScoped<ICopyService, CopyService>();
builder.Services.AddScoped<ILanguageService, LanguageService>();
builder.Services.AddScoped<IInventoryService, InventoryService>();
builder.Services.AddScoped<IExportService, ExportService>();
builder.Services.AddHttpContextAccessor();
builder.Services.AddScoped<ICurrentUserService, CurrentUserService>();
builder.Services.AddHostedService<BookingExpirationService>();

builder.Services.AddAutoMapper(cfg => { }, typeof(UnovaProfile<,,,>));

builder.Services.AddIdentityCore<User>()
    //.AddRoles<IdentityRole>()
    .AddEntityFrameworkStores<UnovaDbContext>()
    .AddErrorDescriber<UnovaIdentityErrors>()
    .AddDefaultTokenProviders()
    .AddSignInManager();
builder.Services.AddAuthentication().AddJwtBearer(cfg =>
{
    cfg.MapInboundClaims = false;
    cfg.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateAudience = false,
        ValidateIssuer = false,
        ValidateLifetime = true,
        ValidateIssuerSigningKey = true,
        IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(builder.Configuration["KEY_JWT"]!)),
        ClockSkew = TimeSpan.Zero
    };
    cfg.Events = new JwtBearerEvents
    {
        //Rechazamos el token si el usuario ya no existe o esta dado de baja
        OnTokenValidated = async context =>
        {
            var db = context.HttpContext.RequestServices.GetRequiredService<UnovaDbContext>();
            var userID = context.Principal?.FindFirst("userID")?.Value;
            var email = context.Principal?.FindFirst("email")?.Value;

            var isActive = int.TryParse(userID, out var ID)
                ? await db.Users.AnyAsync(x => x.Id == ID && x.IsActive)
                : await db.Users.AnyAsync(x => x.Email == email && x.IsActive);

            if (isActive is false)
                context.Fail("El usuario no existe o está dado de baja");
        }
    };
});
builder.Services.AddAuthorization(opt =>
{
    opt.AddPolicy("admin", policy => policy.RequireClaim("admin"));
});

builder.Services.AddCors(policy =>
{
    policy.AddDefaultPolicy(cfg =>
    {
        cfg.AllowAnyHeader().AllowAnyMethod().AllowAnyOrigin();
    });
});

var app = builder.Build();
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.MapScalarApiReference();
}

//Si se configura ADMIN_EMAIL y ese usuario existe, se le asigna el claim admin al arrancar
var adminEmail = app.Configuration["ADMIN_EMAIL"];
if (string.IsNullOrWhiteSpace(adminEmail) is false)
{
    using var scope = app.Services.CreateScope();
    var userManager = scope.ServiceProvider.GetRequiredService<UserManager<User>>();
    var adminUser = await userManager.FindByEmailAsync(adminEmail);

    if (adminUser is null)
        app.Logger.LogWarning("ADMIN_EMAIL {Email} no corresponde a ningún usuario", adminEmail);
    else if ((await userManager.GetClaimsAsync(adminUser)).Any(x => x.Type == "admin") is false)
        await userManager.AddClaimAsync(adminUser, new Claim("admin", "true"));
}

app.MapGet("/", () => "Hello World!");

app.UseHttpsRedirection();
//Idioma de los mensajes, segun la cabecera Accept-Language
app.UseRequestLocalization(cfg =>
{
    cfg.SetDefaultCulture(LanguageRules.CULTURES[0]).AddSupportedCultures(LanguageRules.CULTURES).AddSupportedUICultures(LanguageRules.CULTURES);
    cfg.RequestCultureProviders = [new AcceptLanguageHeaderRequestCultureProvider { Options = cfg }];
});
app.UseMiddleware<UnovaCatchMiddleware>();
app.MapControllers();
app.UseCors();
app.UseAuthentication();
app.UseAuthorization();
app.Run();
