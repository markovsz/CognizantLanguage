using Application;
using ResourcesApi.Extensions;
using ResourcesApi.Middlewares;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.ConfigureDbContext(builder.Configuration);
builder.Services.ConfigureRepositories();
builder.Services.AddAutoMapper(typeof(MappingProfile));
builder.Services.ConfigureApisManager();
builder.Services.ConfigureServices();
builder.Services.AddControllers();
builder.Services.AddCors();

var app = builder.Build();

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

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
