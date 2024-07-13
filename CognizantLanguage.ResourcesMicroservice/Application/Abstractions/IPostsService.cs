using Application.DTOs.Incoming;
using Application.DTOs.Outgoing;

namespace Application.Abstractions;

public interface IPostsService
{
    Task<Guid> CreatePostAsync(PostIncomingDto incomingDto);
    Task<IEnumerable<PostOutgoingDto>> GetPostsAsync();
    Task<PostOutgoingDto> GetPostByIdAsync(Guid id);
    Task DeletePostByIdAsync(Guid id);
}
