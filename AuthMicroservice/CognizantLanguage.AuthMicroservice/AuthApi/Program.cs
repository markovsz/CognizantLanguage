using AuthApi.Extensions;
using Infrastructure.Db;
using Infrastructure.Db.DataSeeds;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.ConfigureDb(builder.Configuration);

builder.Services.ConfigureIdentity();

builder.Services.ConfigureAuthentication(builder.Configuration);

builder.Services.ConfigureServices();

builder.Services.ConfigureXForwardedHeaders(builder.Configuration);

builder.Services.AddControllersWithViews();

builder.Services.ConfigureOpenIddict(builder.Configuration);

builder.Services.AddCors();


var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<DatabaseContext>();
    db.Database.Migrate(); // this runs pending migrations
}

using (var scope = app.Services.CreateScope())
{
    var services = scope.ServiceProvider;

    OpenIdAppClientDataSeed.Configure(services).Wait();
}

// Configure the HTTP request pipeline.

var allowedOrigins = builder.Configuration
    .GetSection("Cors")
    .GetSection("AllowedOrigins").Get<string[]>();


app.UseCors(e =>
{
    e.AllowAnyHeader();
    e.AllowAnyMethod();
    e.AllowCredentials();

    e.WithOrigins(allowedOrigins);
    e.SetIsOriginAllowed((host) => true);

    e.Build();
});

app.UseHttpsRedirection();

app.UseForwardedHeaders();

app.UseRouting();

app.UseAuthentication();

app.UseAuthorization();

app.MapControllers();

app.Run();
