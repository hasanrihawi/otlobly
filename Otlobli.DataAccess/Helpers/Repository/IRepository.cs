namespace Otlobli.DataAccess
{
    public interface IRepository<TEntity> where TEntity : class
    {
        PagedListResult<TEntity> Search(SearchQuery<TEntity> searchQuery);
    }
}