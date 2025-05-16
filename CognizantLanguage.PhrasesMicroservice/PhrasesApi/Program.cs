using Application;
using PhrasesApi.Extensions;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.ConfigureDb(builder.Configuration);
builder.Services.ConfigureRepositories();
builder.Services.AddAutoMapper(typeof(MappingProfile));
builder.Services.ConfigureHttpClientFactory(builder.Configuration);
builder.Services.ConfigureTranslationApiManager();
builder.Services.ConfigureServices();
builder.Services.AddControllers();
builder.Services.AddCors();

var app = builder.Build();

// Configure the HTTP request pipeline.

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

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
