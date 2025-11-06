using Application;
using Infrastructure;
using Microsoft.EntityFrameworkCore;
using PhrasesApi.Extensions;
using PhrasesApi.Middlewares;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.ConfigureDb(builder.Configuration);
builder.Services.ConfigureRepositories();
builder.Services.AddAutoMapper(typeof(MappingProfile));
builder.Services.ConfigureHttpClientFactory(builder.Configuration);
builder.Services.ConfigureTranslationApiManager();
builder.Services.ConfigureServices();
builder.Services.ConfigureOauth(builder.Configuration);
builder.Services.AddControllers();
builder.Services.ConfigureFilters();
builder.Services.AddCors();

var app = builder.Build();

// Configure the HTTP request pipeline.

using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<RepositoryContext>();
    db.Database.Migrate(); // this runs pending migrations
}

var gatewayDomain = builder.Configuration
    .GetSection("GatewayDomain").Value;

app.UseCors(e =>
{
    e.AllowAnyHeader();
    e.AllowAnyMethod();
    e.AllowCredentials();

    e.WithOrigins(new[] { gatewayDomain });
    e.SetIsOriginAllowed((host) => true);

    e.Build();
});

app.UseMiddleware<ExceptionsHandler>();

app.UseAuthentication();

app.UseAuthorization();

app.MapControllers();

app.Run();
