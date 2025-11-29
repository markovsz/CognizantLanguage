using Application;
using Quartz;
using ResourcesApi.Extensions;
using ResourcesApi.Jobs;
using ResourcesApi.Middlewares;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.ConfigureDbContext(builder.Configuration);
builder.Services.ConfigureRepositories();
builder.Services.AddAutoMapper(typeof(MappingProfile));
builder.Services.ConfigureApisManager();
builder.Services.ConfigureHttpClient(builder.Configuration);
builder.Services.ConfigureSecrets();
builder.Services.ConfigureServices();
builder.Services.ConfigureOauth(builder.Configuration);
builder.Services.AddControllers();
builder.Services.ConfigureFilters();
builder.Services.AddCors();
builder.Services.ConfigureQuartz();

var app = builder.Build();


var redditSessionJobKey = new JobKey("reddit-session-keeper", "jobs");
var dbSeedingJobKey = new JobKey("db-seeding", "jobs");

var updateRedditSessionTrigger = TriggerBuilder.Create()
    .WithIdentity("trigger-to-update-session", "triggers")
    .ForJob(redditSessionJobKey)
    .StartAt(DateTimeOffset.Now)
    .WithCalendarIntervalSchedule(e => e.WithIntervalInHours(20))
    .Build();

var prepareDbTrigger = TriggerBuilder.Create()
    .WithIdentity("trigger-to-prepare-db", "triggers")
    .ForJob(dbSeedingJobKey)
    .StartAt(DateTimeOffset.Now)
    .Build();

var redditSessionJobDetail = JobBuilder.Create<RedditSessionKeeperJob>()
    .WithIdentity(redditSessionJobKey)
    .Build();

var dbSeedingJobDetail = JobBuilder.Create<DbSeedingJob>()
    .WithIdentity(dbSeedingJobKey)
    .Build();

var scheduler = await app.Services
    .GetRequiredService<ISchedulerFactory>()
    .GetScheduler();

await scheduler.ScheduleJob(redditSessionJobDetail, updateRedditSessionTrigger);
await scheduler.ScheduleJob(dbSeedingJobDetail, prepareDbTrigger);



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
