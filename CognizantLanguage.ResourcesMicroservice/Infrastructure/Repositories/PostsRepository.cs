using Domain.Abstractions;
using Domain.Entities;
using Domain.RequestParameters;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repositories;

public class PostsRepository : IPostsRepository
{
    private const string CreatePostProcCall = "EXEC [dbo].[CreatePost] @Id, @SourceUrl, @ResourceId, @Content;";
    private const string GetPostByIdProcCall = "EXEC [dbo].[GetPostById] @Id;";
    private const string GetPostsProcCall = "EXEC [dbo].[GetPosts];";
    private const string UpdatePostProcCall = "EXEC [dbo].[UpdatePost] @Id, @SourceUrl, @ResourceId, @Content;";
    private const string DeletePostByIdProcCall = "EXEC [dbo].[DeletePostById] @Id;";
    
    private RepositoryContext _repositoryContext;

    public PostsRepository(RepositoryContext repositoryContext)
    {
        _repositoryContext = repositoryContext;
    }

    public async Task CreateAsync(Post entity)
    {
        var parameters = new SqlParameter[]
        {
            new SqlParameter() { ParameterName = "@Id", Value = entity.Id },
            new SqlParameter() { ParameterName = "@SourceUrl", Value = entity.SourceUrl },
            new SqlParameter() { ParameterName = "@ResourceId", Value = entity.ResourceId },
            new SqlParameter() { ParameterName = "@Content", Value = entity.Content },
        };

        await _repositoryContext.Database
            .ExecuteSqlRawAsync(CreatePostProcCall, parameters);
    }

    public async Task DeleteByIdAsync(Guid id)
    {
        var parameters = new SqlParameter[]
        {
            new SqlParameter() { ParameterName = "@Id", Value = id },
        };

        var result = await _repositoryContext.Database
            .ExecuteSqlRawAsync(DeletePostByIdProcCall, parameters);
    }

    public async Task<IEnumerable<Post>> GetAsync(PostParameters parameters)
    {
        var sqlParameters = new SqlParameter[]
        {
            new SqlParameter() { ParameterName = "@PhraseText", Value = parameters.PhraseText },
            new SqlParameter() { ParameterName = "@ResourceName", Value = parameters.ResourceName },
            new SqlParameter() { ParameterName = "@PhraseId", Value = parameters.PhraseId },
        };

        var result = await _repositoryContext.Posts
            .FromSqlRaw(GetPostsProcCall, sqlParameters)
            .ToListAsync();
        return result;
    }

    public async Task<Post> GetByIdAsync(Guid id)
    {
        var parameters = new SqlParameter[]
        {
            new SqlParameter() { ParameterName = "@Id", Value = id },
        };

        var result = await _repositoryContext.Posts
            .FromSqlRaw(GetPostByIdProcCall, parameters)
            .ToListAsync();

        return result.FirstOrDefault();
    }

    public async Task UpdateAsync(Post entity)
    {
        var parameters = new SqlParameter[]
        {
            new SqlParameter() { ParameterName = "@Id", Value = entity.Id },
            new SqlParameter() { ParameterName = "@SourceUrl", Value = entity.SourceUrl },
            new SqlParameter() { ParameterName = "@ResourceId", Value = entity.ResourceId },
            new SqlParameter() { ParameterName = "@Content", Value = entity.Content },
        };

        await _repositoryContext.Database
            .ExecuteSqlRawAsync(UpdatePostProcCall, parameters);
    }
}
