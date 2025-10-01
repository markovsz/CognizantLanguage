using Domain.Abstractions;
using Domain.Entities;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repositories;

public class ResourcesRepository : IResourcesRepository
{
    private const string CreateResourceProcCall = "EXEC [CognizantLanguage_ResourcesDB].[dbo].[CreateResource] @Id, @Name;";
    private const string GetResourceByIdProcCall = "EXEC [CognizantLanguage_ResourcesDB].[dbo].[GetResourceById] @Id;";
    private const string GetResourceByNameProcCall = "EXEC [CognizantLanguage_ResourcesDB].[dbo].[GetResourceByName] @Name;";
    private const string GetResourcesProcCall = "EXEC [CognizantLanguage_ResourcesDB].[dbo].[GetResources];";
    private const string UpdateResourceProcCall = "EXEC [CognizantLanguage_ResourcesDB].[dbo].[UpdateResource] @Id, @Name;";
    private const string DeleteResourceByIdProcCall = "EXEC [CognizantLanguage_ResourcesDB].[dbo].[DeleteResourceById] @Id;";

    private RepositoryContext _repositoryContext;

    public ResourcesRepository(RepositoryContext repositoryContext)
    {
        _repositoryContext = repositoryContext;
    }

    public async Task CreateAsync(Resource entity)
    {
        var parameters = new SqlParameter[]
        {
            new SqlParameter() { ParameterName = "@Id", Value = entity.Id },
            new SqlParameter() { ParameterName = "@Name", Value = entity.Name },
        };

        await _repositoryContext.Database
            .ExecuteSqlRawAsync(CreateResourceProcCall, parameters);
    }

    public async Task DeleteByIdAsync(Guid id)
    {
        var parameters = new SqlParameter[]
        {
            new SqlParameter() { ParameterName = "@Id", Value = id },
        };

        await _repositoryContext.Database
            .ExecuteSqlRawAsync(DeleteResourceByIdProcCall, parameters);
    }

    public async Task<IEnumerable<Resource>> GetAsync()
    {
        var result = await _repositoryContext.Resources
            .FromSqlRaw(GetResourcesProcCall)
            .ToListAsync();

        return result;
    }

    public async Task<Resource> GetByIdAsync(Guid id)
    {
        var parameters = new SqlParameter[]
        {
            new SqlParameter() { ParameterName = "@Id", Value = id },
        };

        var result = await _repositoryContext.Resources
            .FromSqlRaw(GetResourceByIdProcCall, parameters)
            .ToListAsync();

        return result.FirstOrDefault();
    }

    public async Task<Resource> GetByNameAsync(string name)
    {
        var parameters = new SqlParameter[]
        {
            new SqlParameter() { ParameterName = "@Name", Value = name },
        };

        var result = await _repositoryContext.Resources
            .FromSqlRaw(GetResourceByNameProcCall, parameters)
            .ToListAsync();

        return result.FirstOrDefault();
    }

    public async Task UpdateAsync(Resource entity)
    {
        var parameters = new SqlParameter[]
        {
            new SqlParameter() { ParameterName = "@Id", Value = entity.Id },
            new SqlParameter() { ParameterName = "@Name", Value = entity.Name },
        };

        await _repositoryContext.Database
            .ExecuteSqlRawAsync(UpdateResourceProcCall, parameters);
    }
}
