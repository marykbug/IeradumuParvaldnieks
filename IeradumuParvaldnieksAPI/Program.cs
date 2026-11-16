using IeradumuParvaldnieksApplication;
using IeradumuParvaldnieksInfrastructure;
using IeradumuParvaldnieksTestData;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Pievieno kontrolierus.
builder.Services.AddControllers();

// Pievieno OpenAPI.
builder.Services.AddOpenApi();

// Pieslēdz SQL Server datubāzi.
string connectionString =
    builder.Configuration.GetConnectionString("IeradumuDatubaze")
    ?? throw new InvalidOperationException(
        "Datubāzes savienojuma virkne nav atrasta."
    );

builder.Services.AddDbContext<IeradumuDbContext>(
    options =>
        options.UseSqlServer(connectionString)
);

// Izmanto datubāzes glabātuvi.
builder.Services.AddScoped<
    IIeradumuRepository,
    DatubazesIeradumuRepository>();

// Aplikācijas slāņa serviss.
builder.Services.AddScoped<IeradumuService>();

var app = builder.Build();

// Ja datubāze ir tukša, pievieno testa datus.
using (IServiceScope scope =
       app.Services.CreateScope())
{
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
            await repository.PievienotAsync(
                ieradums
            );
        }
    }
}

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

app.MapControllers();

app.Run();