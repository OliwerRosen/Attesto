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


var app = builder.Build();
app.UseAuthentication();
app.UseAuthorization();
app.UseMiddleware<CompanyResolutionMiddleware>();

app.UseFastEndpoints();
app.UseSwagger();
app.MapControllers();
app.Run();