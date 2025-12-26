using Domain.Abstractions;
using Domain.Entities;
using Domain.RequestParameters;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repositories;

public class PhrasePostMatchesRepository : IPhrasePostMatchesRepository
{
    private const string CreateMatchProcCall = "EXEC [CognizantLanguage_ResourcesDB].[dbo].[CreatePhrasePostMatch] @Id, @PhraseId, @PostId;";
    private const string GetMatchByIdProcCall = "EXEC [CognizantLanguage_ResourcesDB].[dbo].[GetPhrasePostMatchById] @Id;";
    private const string GetMatchesProcCall = "EXEC [CognizantLanguage_ResourcesDB].[dbo].[GetPhrasePostMatches] @PostId, @PhraseId, @PhraseText, @Page, @Size;";
    private const string DeleteMatchByIdProcCall = "EXEC [CognizantLanguage_ResourcesDB].[dbo].[DeletePhrasePostMatchById] @Id;";

    private RepositoryContext _repositoryContext;

    public PhrasePostMatchesRepository(RepositoryContext repositoryContext)
    {
        _repositoryContext = repositoryContext;
    }

    public async Task CreateAsync(PhrasePostMatch entity)
    {
        var parameters = new SqlParameter[]
        {
            new SqlParameter() { ParameterName = "@Id", Value = entity.Id },
            new SqlParameter() { ParameterName = "@PhraseId", Value = entity.PhraseId },
            new SqlParameter() { ParameterName = "@PostId", Value = entity.PostId },
        };

        await _repositoryContext.Database
            .ExecuteSqlRawAsync(CreateMatchProcCall, parameters);
    }

    public async Task DeleteByIdAsync(Guid id)
    {
        var parameters = new SqlParameter[]
        {
            new SqlParameter() { ParameterName = "@Id", Value = id },
        };

        await _repositoryContext.Database
            .ExecuteSqlRawAsync(DeleteMatchByIdProcCall, parameters);
    }

    public async Task<PhrasePostMatch> GetByIdAsync(Guid id)
    {
        var parameters = new SqlParameter[]
        {
            new SqlParameter() { ParameterName = "@Id", Value = id },
        };

        var result = await _repositoryContext.PhrasePostMatches
            .FromSqlRaw(GetMatchByIdProcCall, parameters)
            .ToListAsync();

        return result.FirstOrDefault();
    }

    public async Task<IEnumerable<PhrasePostMatch>> GetMatchesAsync(PhrasePostMatchParameters requestParams)
    {
        var parameters = new SqlParameter[]
        {
            new SqlParameter() { ParameterName = "@PostId", Value = requestParams.PostId.HasValue ? requestParams.PostId : DBNull.Value },
            new SqlParameter() { ParameterName = "@PhraseId", Value = requestParams.PhraseId.HasValue ? requestParams.PhraseText : DBNull.Value  },
            new SqlParameter() { ParameterName = "@PhraseText", Value = requestParams.PhraseText is not null ? requestParams.PhraseText : DBNull.Value },
            new SqlParameter() { ParameterName = "@Page", Value = requestParams.Page },
            new SqlParameter() { ParameterName = "@Size", Value = requestParams.Size }
        };

        var result = await _repositoryContext.PhrasePostMatches
            .FromSqlRaw(GetMatchesProcCall, parameters)
            .ToListAsync();

        return result;
    }
}
