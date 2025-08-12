using Attesto.Api.Dev;
using Attesto.Api.ServiceDependencies;
using FastEndpoints;
using FastEndpoints.Swagger;

var builder = WebApplication.CreateBuilder(args);
var configuration = builder.Configuration;

builder.Services.AddApplicationServices(configuration);
builder.Services.AddInfrastructureServices(configuration);
builder.Services.AddApiServices(configuration);

builder.Services.AddControllers();
builder.Services.AddFastEndpoints();

builder.Services.SwaggerDocument(o =>
{
    o.DocumentSettings = s =>
    {
        s.Title = "Attesto API";
        s.Version = "v1";

        // ⬇️ call AddAuth on *s* (NSwag OpenApiDocumentGeneratorSettings)
        s.AddAuth("Bearer", new NSwag.OpenApiSecurityScheme
        {
            Type = NSwag.OpenApiSecuritySchemeType.Http,
            Scheme = "bearer",
            BearerFormat = "JWT",
            In = NSwag.OpenApiSecurityApiKeyLocation.Header,
            Name = "Authorization",
            Description = "Paste only the JWT token (no 'Bearer ' prefix)."
        });
    };
});

var app = builder.Build();

app.UseAuthentication();
app.UseAuthorization();
app.UseFastEndpoints();

if (app.Environment.IsDevelopment())
{
    await app.EnsureSeededAsync();
    app.UseSwaggerGen(); // FastEndpoints.Swagger UI
}

app.MapControllers();
app.Run();