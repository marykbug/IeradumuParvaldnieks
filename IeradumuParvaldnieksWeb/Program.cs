using IeradumuParvaldnieksWeb.Components;
using IeradumuParvaldnieksWeb.Services;

var builder = WebApplication.CreateBuilder(args);

string apiBaseUrl =
    builder.Configuration["ApiBaseUrl"]
    ?? throw new InvalidOperationException(
        "API adrese nav norādīta."
    );

// Ieradumu API serviss
builder.Services.AddHttpClient<APIIeradumuService>(
    client =>
    {
        client.BaseAddress = new Uri(apiBaseUrl);
        client.Timeout = TimeSpan.FromSeconds(5);
    }
);

// Autentifikācijas API serviss
builder.Services.AddHttpClient<AuthApiService>(
    client =>
    {
        client.BaseAddress = new Uri(apiBaseUrl);
        client.Timeout = TimeSpan.FromSeconds(5);
    }
);

// Lokālā datu glabāšana un sinhronizācija
builder.Services.AddScoped<WebIeradumuStorageService>();
builder.Services.AddScoped<WebIeradumuSyncService>();
builder.Services.AddScoped<WebAuthStorageService>();
builder.Services.AddScoped<WebAuthStateService>();

// Add services to the container.
builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
    app.UseHsts();
}

app.UseStatusCodePagesWithReExecute(
    "/not-found",
    createScopeForStatusCodePages: true
);

app.UseHttpsRedirection();

app.UseAntiforgery();

app.MapStaticAssets();

app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();

app.Run();
