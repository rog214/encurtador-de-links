using Microsoft.EntityFrameworkCore;
using EncurtadorLinks.Api.Infraestrutura;
using EncurtadorLinks.Api.Endpoints;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddOpenApi();
builder.Services.AddAuthorization();

builder.Services.AddDbContext<DbPrincipal>(options =>
    options.UseSqlite("Data Source=app.db"));

builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll",
        policy =>
        {
            policy.AllowAnyOrigin()
                  .AllowAnyHeader()
                  .AllowAnyMethod();
        });
});

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseCors("AllowAll");

app.UseDefaultFiles();
app.UseStaticFiles();

app.UseAuthorization();

app.AdicionarEndpointsUrl();

app.MapFallbackToFile("index.html");

using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<DbPrincipal>();
    db.Database.EnsureCreated();
}

app.MapGet("/api/diagnostico", (IWebHostEnvironment env) =>
{
    var rootPath = env.ContentRootPath;
    var webRoot = env.WebRootPath;
    
    var rootFiles = Directory.GetFiles(rootPath).Select(Path.GetFileName).ToArray();
    var wwwrootFiles = Directory.Exists(Path.Combine(rootPath, "wwwroot")) 
        ? Directory.GetFiles(Path.Combine(rootPath, "wwwroot")).Select(Path.GetFileName).ToArray() 
        : new[] { "Pasta wwwroot não encontrada" };

    return Results.Ok(new 
    { 
        Environment = env.EnvironmentName,
        ContentRootPath = rootPath,
        WebRootPath = webRoot,
        RootFiles = rootFiles,
        WwwRootFiles = wwwrootFiles
    });
});

app.Run();
