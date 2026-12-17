namespace ResponsiJunpro.Data;

public interface IReadRepository<T> where T : class
{
    Task<List<T>> GetAllAsync();
}

public interface IRepository<T> : IReadRepository<T> where T : class
{
    Task<int> InsertAsync(T entity);
    Task<bool> UpdateAsync(T entity);
    Task<bool> DeleteAsync(int id);
}
