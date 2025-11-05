using Domain.Abstractions;
using Domain.Entities;
using Domain.Models;
using Domain.RequestParameters;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using System.Data;

namespace Infrastructure.Repositories;

public class PostsRepository : IPostsRepository
{
    private const string CreatePostProcCall = "EXEC [CognizantLanguage_ResourcesDB].[dbo].[CreatePost] @Id, @SourceUrl, @ResourceId, @Content, @UserId;";
    private const string GetPostByIdProcCall = "EXEC [CognizantLanguage_ResourcesDB].[dbo].[GetPostById] @Id;";
    private const string GetPostsProcCall = "EXEC [CognizantLanguage_ResourcesDB].[dbo].[GetPosts] @Content, @ResourceName, @PhraseId, @UserId, @Page, @Size;";
    private const string GetPostsCountProcCall = "EXEC [CognizantLanguage_ResourcesDB].[dbo].[GetPostsCount] @Content, @ResourceName, @PhraseId, @UserId, @Count output;";
    private const string UpdatePostProcCall = "EXEC [CognizantLanguage_ResourcesDB].[dbo].[UpdatePost] @Id, @SourceUrl, @ResourceId, @Content;";
    private const string DeletePostByIdProcCall = "EXEC [CognizantLanguage_ResourcesDB].[dbo].[DeletePostById] @Id;";
    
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
            new SqlParameter() { ParameterName = "@UserId", Value = (entity.UserId) }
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

    public async Task<IEnumerable<ViewPostModel>> GetAsync(PostParameters parameters)
    {

        var sqlParameters = new SqlParameter[]
        {
            new SqlParameter() 
            { 
                ParameterName = "@Content", 
                Value = ((object)parameters.Content ?? DBNull.Value) 
            },
            new SqlParameter() 
            { 
                ParameterName = "@ResourceName", 
                Value = ((object)parameters.ResourceName ?? DBNull.Value) 
            },
            new SqlParameter() 
            { 
                ParameterName = "@PhraseId", 
                Value = ((object)parameters.PhraseId ?? DBNull.Value)
            },
            new SqlParameter()
            {
                ParameterName = "@UserId",
                Value = ((object)parameters.UserId ?? DBNull.Value)
            },
            new SqlParameter() 
            { 
                ParameterName = "@Page", 
                Value = ((object)parameters.Page ?? DBNull.Value)
            },
            new SqlParameter() 
            { 
                ParameterName = "@Size", 
                Value = ((object)parameters.Size ?? DBNull.Value)
            },
        };

        var result = await _repositoryContext.Set<ViewPostModel>()
            .FromSqlRaw(GetPostsProcCall, sqlParameters)
            .ToListAsync();

        return result;
    }

    public async Task<int> GetCountAsync(PostParameters parameters)
    {
        var sqlParameters = new SqlParameter[]
        {
            new SqlParameter()
            {
                ParameterName = "@Content",
                Value = ((object)parameters.Content ?? DBNull.Value)
            },
            new SqlParameter()
            {
                ParameterName = "@ResourceName",
                Value = ((object)parameters.ResourceName ?? DBNull.Value)
            },
            new SqlParameter()
            {
                ParameterName = "@PhraseId",
                Value = ((object)parameters.PhraseId ?? DBNull.Value)
            },
            new SqlParameter()
            {
                ParameterName = "@UserId",
                Value = ((object)parameters.UserId ?? DBNull.Value)
            },
            new SqlParameter()
            {
                ParameterName = "@Count",
                Direction = ParameterDirection.Output,
                SqlDbType = SqlDbType.Int,
            },
        };

        await _repositoryContext.Database.ExecuteSqlRawAsync(GetPostsCountProcCall, sqlParameters);

        int countParam = (int)sqlParameters.Where(e => e.ParameterName == "@Count").FirstOrDefault()?.Value;

        return countParam;
    }

    public async Task<ViewPostModel> GetByIdAsync(Guid id)
    {
        var parameters = new SqlParameter[]
        {
            new SqlParameter() { ParameterName = "@Id", Value = id },
        };

        var result = await _repositoryContext.Set<ViewPostModel>()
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
