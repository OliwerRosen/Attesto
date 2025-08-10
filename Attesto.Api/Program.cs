using Attesto.Api.ServiceDependencies;
using Attesto.Api.ServiceDependencies.MiddleWare;
using FastEndpoints;
using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.DependencyInjection;

var builder = WebApplication.CreateBuilder(args);
var configuration = builder.Configuration;

builder.Services.AddApplicationServices(configuration);
builder.Services.AddInfrastructureServices(configuration);
builder.Services.AddApiServices(configuration);
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(opts =>
{
    //opts.SchemaFilter<OptionalSchemaFilter>();
    //opts.SchemaFilter<DefaultValueSchemaFilter>();
    //opts.SchemaFilter<EmptyStringDefaultSchemaFilter>();
});

var app = builder.Build();
app.UseAuthentication();
app.UseAuthorization();
//app.UseMiddleware<CompanyLookup>();

app.UseFastEndpoints();
if (app.Environment.IsDevelopment())
{
    //app.MapOpenApi();
    app.UseSwagger();
    app.UseSwaggerUI();
}
app.MapControllers();
app.Run();