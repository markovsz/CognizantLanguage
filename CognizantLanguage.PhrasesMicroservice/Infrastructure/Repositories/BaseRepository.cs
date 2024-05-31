using Domain.Abstractions;
using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace Infrastructure.Repositories;

public class BaseRepository<T> : IBaseRepository<T> where T : BaseEntity
{
	private readonly RepositoryContext _context;

    protected BaseRepository(RepositoryContext context)
	{
		_context = context;
	}

	public async Task<T> CreateAsync(T entity)
	{
		var entities = await _context.AddAsync(entity);
		return entities.Entity;
	}

	public async virtual Task<T> GetByIdAsync(Guid id, bool trackChanges)
	{
		var entities = GetByCondition(e => e.Id.Equals(id), trackChanges);
		var entity = await entities.FirstOrDefaultAsync();
		return entity;
	}

	protected IQueryable<T> GetByCondition(Expression<Func<T, bool>> expr, bool trackChanges)
	{
		var entities = _context.Set<T>()
				.Where(expr);
        return trackChanges ? entities : entities.AsNoTracking(); 
    }

    public async virtual Task<IEnumerable<T>> GetAsync() =>
        await GetByCondition(e => true, false)
		.ToListAsync();

    public void Update(T entity) =>
		_context.Update(entity);
	
	public void Delete(T entity) =>
		_context.Remove(entity);

	public async Task SaveChangesAsync() =>
		await _context.SaveChangesAsync();
}
