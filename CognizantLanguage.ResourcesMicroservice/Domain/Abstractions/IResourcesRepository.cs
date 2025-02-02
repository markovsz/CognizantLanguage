using Domain.Entities;

namespace Domain.Abstractions;

public interface IResourcesRepository
{
    Task CreateAsync(Resource entity);
    Task<Resource> GetByIdAsync(Guid id);
    Task<Resource> GetByNameAsync(string name);
    Task<IEnumerable<Resource>> GetAsync();
    Task UpdateAsync(Resource entity);
    Task DeleteByIdAsync(Guid id);
}
