using Domain.Abstractions;
using Domain.Entities;
using Domain.Enums;
using Quartz;

namespace ResourcesApi.Jobs;

public class DbSeedingJob : IJob
{
    private readonly IServiceProvider _services;

    public DbSeedingJob(IServiceProvider services)
    {
        _services = services;
    }

    public Task Execute(IJobExecutionContext context)
    {
        using (var scope = _services.CreateScope())
        {
            var resourcesRepository = scope.ServiceProvider.GetRequiredService<IResourcesRepository>();

            foreach (var resourceSiteName in Enum.GetNames<ResourceSite>())
            {
                var resource = resourcesRepository.GetByNameAsync(resourceSiteName).Result;
                if (resource is not null)
                    continue;
                var newResource = new Resource() { Id = Guid.NewGuid(), Name = resourceSiteName };

                resourcesRepository.CreateAsync(newResource).Wait();
            }
        }

        return Task.CompletedTask;
    }
}
