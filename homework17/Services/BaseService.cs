namespace homework17.Services;

public abstract class BaseService<T>
{
    public abstract void Add(T obj);
    public abstract void Delete(int id);
    public abstract void Update(int id, T obj);
    public abstract List<T> GetAll();
    public abstract T? GetById(int id);
}