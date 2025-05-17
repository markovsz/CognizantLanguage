using Application.DTOs.Incoming;
using Application.DTOs.Outgoing;
using Domain.RequestParameters;

namespace Application.Abstractions;

public interface IPostsService
{
    Task<Guid> CreatePostAsync(PostIncomingDto incomingDto);
    Task<IEnumerable<PostOutgoingDto>> GetPostsAsync(PostParameters parameters);
    Task<PostOutgoingDto> GetPostByIdAsync(Guid id);
    Task<PostContentItemsOutgoingDto> GetPostContentItemsByUrlAsync(Guid id);
    Task<PostContentItemsOutgoingDto> GetExternalPostContentItemsByUrlAsync(string url);
    Task DeletePostByIdAsync(Guid id);
}
