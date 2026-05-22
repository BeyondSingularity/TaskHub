namespace TaskHub.Repositories;

public interface IRepository<T>
{
    void Add(T item);
    bool Remove(Guid id);
    T? GetById(Guid id);
    IReadOnlyList<T> GetAll();
    bool Update(T item);
    void ReplaceAll(IEnumerable<T> items);
}
