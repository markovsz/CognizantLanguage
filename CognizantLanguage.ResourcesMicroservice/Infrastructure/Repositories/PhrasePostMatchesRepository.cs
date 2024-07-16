using Domain.Abstractions;
using Domain.Models;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repositories;

public class PhrasePostMatchesRepository : IPhrasePostMatchesRepository
{
    private const string CreateMatchProcCall = "EXEC [dbo].[CreatePhrasePostMatch] @Id, @PhraseId, @PostId;";
    private const string GetMatchByIdProcCall = "EXEC [dbo].[GetPhrasePostMatchById] @Id;";
    private const string GetMatchesByPhraseIdProcCall = "EXEC [dbo].[GetPhrasePostMatchesByPhraseId] @PhraseId;";
    private const string GetMatchesByPostIdProcCall = "EXEC [dbo].[GetPhrasePostMatchesByPostId] @PostId;";
    private const string DeleteMatchByIdProcCall = "EXEC [dbo].[DeletePhrasePostMatchById] @Id;";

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

    public async Task<IEnumerable<PhrasePostMatch>> GetMatchesByPhraseIdAsync(Guid phraseId)
    {
        var parameters = new SqlParameter[]
        {
            new SqlParameter() { ParameterName = "@PhraseId", Value = phraseId,  },
        };

        var result = await _repositoryContext.PhrasePostMatches
            .FromSqlRaw(GetMatchesByPhraseIdProcCall, parameters)
            .ToListAsync();

        return result;
    }

    public async Task<IEnumerable<PhrasePostMatch>> GetMatchesByPostIdAsync(Guid postId)
    {
        var parameters = new SqlParameter[]
        {
            new SqlParameter() { ParameterName = "@PostId", Value = postId },
        };

        var result = await _repositoryContext.PhrasePostMatches
            .FromSqlRaw(GetMatchesByPostIdProcCall, parameters)
            .ToListAsync();

        return result;
    }
}
