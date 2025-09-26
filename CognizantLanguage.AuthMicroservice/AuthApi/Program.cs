using AuthApi.Extensions;
using Infrastructure.Db;
using Infrastructure.Db.DataSeeds;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.ConfigureDb(builder.Configuration);

builder.Services.ConfigureIdentity();

builder.Services.ConfigureAuthentication(builder.Configuration);

builder.Services.ConfigureXForwardedHeaders(builder.Configuration);

builder.Services.AddControllersWithViews();

builder.Services.ConfigureOpenIddict(builder.Configuration);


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

app.UseHttpsRedirection();

app.UseForwardedHeaders();

app.UseRouting();

app.UseAuthentication();

app.UseAuthorization();

app.MapControllers();

app.Run();
