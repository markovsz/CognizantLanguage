namespace Domain.Abstractions;

public interface IBaseRepository<T>
{
    Task<T> CreateAsync(T phrase);
    Task<T> GetByIdAsync(Guid id, bool trackChanges);
    Task<IEnumerable<T>> GetAsync();
    void Update(T phrase);
    void Delete(T phrase);
    Task SaveChangesAsync();
}
