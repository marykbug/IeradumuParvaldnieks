using IeradumuParvaldnieksApplication;
using IeradumuParvaldnieksInfrastructure;
using IeradumuParvaldnieksTestData;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddOpenApi();

string connectionString =
    builder.Configuration.GetConnectionString("IeradumuDatubaze")
    ?? throw new InvalidOperationException(
        "Datubāzes savienojuma virkne nav atrasta."
    );

builder.Services.AddDbContext<IeradumuDbContext>(
    options =>
        options.UseSqlServer(connectionString)
);

builder.Services.AddScoped<
    IIeradumuRepository,
    DatubazesIeradumuRepository>();

builder.Services.AddScoped<IeradumuService>();

var app = builder.Build();

// Automātiski izveido datubāzi un pielieto visas migrācijas.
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
app.MapControllers();
app.Run();