using System.Text;
using IeradumuParvaldnieksApplication;
using IeradumuParvaldnieksInfrastructure;
using IeradumuParvaldnieksTestData;
using IeradumuParvaldnieksAPI.Services;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddOpenApi();

string connectionString =
    builder.Configuration.GetConnectionString("IeradumuDatubaze")
    ?? throw new InvalidOperationException(
        "Datubāzes savienojuma virkne nav atrasta."
    );

// JWT konfigurācija
string jwtKey =
    builder.Configuration["Jwt:Key"]
    ?? throw new InvalidOperationException(
        "JWT atslēga nav konfigurēta."
    );

string jwtIssuer =
    builder.Configuration["Jwt:Issuer"]
    ?? throw new InvalidOperationException(
        "JWT issuer nav konfigurēts."
    );

string jwtAudience =
    builder.Configuration["Jwt:Audience"]
    ?? throw new InvalidOperationException(
        "JWT audience nav konfigurēts."
    );

// Datubāze
builder.Services.AddDbContext<IeradumuDbContext>(
    options =>
        options.UseSqlServer(connectionString)
);

builder.Services.AddScoped<
    IIeradumuRepository,
    DatubazesIeradumuRepository>();

builder.Services.AddScoped<IeradumuService>();

// Lietotāju autentifikācija
builder.Services.AddScoped<
    IPasswordHasher<LietotajsEntity>,
    PasswordHasher<LietotajsEntity>>();

builder.Services.AddScoped<LietotajuService>();
builder.Services.AddScoped<JwtService>();

// JWT tokenu pārbaude
builder.Services.AddAuthentication(
    JwtBearerDefaults.AuthenticationScheme
)
.AddJwtBearer(options =>
{
    options.TokenValidationParameters =
        new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidIssuer = jwtIssuer,

            ValidateAudience = true,
            ValidAudience = jwtAudience,

            ValidateIssuerSigningKey = true,
            IssuerSigningKey =
                new SymmetricSecurityKey(
                    Encoding.UTF8.GetBytes(jwtKey)
                ),

            ValidateLifetime = true,
            ClockSkew = TimeSpan.Zero
        };
});

builder.Services.AddAuthorization();

var app = builder.Build();

// Automātiski izveido datubāzi un pielieto migrācijas.
using (IServiceScope scope = app.Services.CreateScope())
{
    IeradumuDbContext dbContext =
        scope.ServiceProvider
            .GetRequiredService<IeradumuDbContext>();

    await dbContext.Database.MigrateAsync();

    IIeradumuRepository repository =
        scope.ServiceProvider
            .GetRequiredService<IIeradumuRepository>();

    var ieradumi =
        await repository.IegutVisusAsync();

    if (ieradumi.Count == 0)
    {
        var testaIeradumi =
            IeradumsTestData.IzveidotIeradumus();

        foreach (var ieradums in testaIeradumi)
        {
            await repository.PievienotAsync(ieradums);
        }
    }
}

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}
else
{
    app.UseHttpsRedirection();
}

// Autentifikācijas un autorizācijas middleware
app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.Run();
