using Domain.Entities;
using Domain.RequestParameters;

namespace Domain.Abstractions;

public interface IPostsRepository
{
    Task CreateAsync(Post entity);
    Task<Post> GetByIdAsync(Guid id);
    Task<IEnumerable<Post>> GetAsync(PostParameters parameters);
    Task UpdateAsync(Post entity);
    Task DeleteByIdAsync(Guid id);
}
