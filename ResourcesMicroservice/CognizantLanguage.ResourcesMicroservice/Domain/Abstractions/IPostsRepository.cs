using Domain.Entities;
using Domain.Models;
using Domain.RequestParameters;

namespace Domain.Abstractions;

public interface IPostsRepository
{
    Task CreateAsync(Post entity);
    Task<ViewPostModel> GetByIdAsync(Guid id);
    Task<IEnumerable<ViewPostModel>> GetAsync(PostParameters parameters);
    Task<int> GetCountAsync(PostParameters parameters);
    Task UpdateAsync(Post entity);
    Task DeleteByIdAsync(Guid id);
}
