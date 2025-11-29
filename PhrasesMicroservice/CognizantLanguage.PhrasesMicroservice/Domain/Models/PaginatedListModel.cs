namespace Domain.Models;

public class PaginatedListModel<TEntity>
{
    public IEnumerable<TEntity> List { get; set; }
    public int Page { get; set; }
    public int PageSize { get; set; }
    public int Count { get; set; }
}
