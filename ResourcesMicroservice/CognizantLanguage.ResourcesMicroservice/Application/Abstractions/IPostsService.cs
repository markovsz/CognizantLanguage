using Application.DTOs.Incoming;
using Application.DTOs.Outgoing;
using Domain.Models;
using Domain.RequestParameters;

namespace Application.Abstractions;

public interface IPostsService
{
    Task<Guid> CreatePostAsync(PostIncomingDto incomingDto, Guid userId);
    Task<PaginatedListModel<PostOutgoingDto>> GetPostsAsync(PostParameters parameters);
    Task<PostOutgoingDto> GetPostByIdAsync(Guid id, Guid userId);
    Task<PostContentItemsOutgoingDto> GetPostContentItemsByUrlAsync(Guid id, Guid userId);
    Task<PostContentItemsOutgoingDto> GetExternalPostContentItemsByUrlAsync(string url);
    Task DeletePostByIdAsync(Guid id, Guid userId);
}
