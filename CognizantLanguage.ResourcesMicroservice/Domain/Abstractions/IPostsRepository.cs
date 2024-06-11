using Domain.Models;

namespace Domain.Abstractions;

public interface IPostsRepository
{
    Task CreateAsync(Post entity);
    Task<Post> GetByIdAsync(Guid id);
    Task<IEnumerable<Post>> GetAsync();
    Task UpdateAsync(Post entity);
    Task DeleteByIdAsync(Guid id);
}
