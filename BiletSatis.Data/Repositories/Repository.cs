// Repositories/Repository.cs  (arayüz + generic sınıf aynı dosyada)
using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore;

namespace BiletSatis.Data.Repositories;

public interface IRepository<T> where T : class
{
    List<T> GetAll(params Expression<Func<T, object?>>[] includes);
    T? GetById(int id);
    void Add(T entity);
    void Update(T entity);
    void Delete(T entity);
}

public class Repository<T> : IRepository<T> where T : class
{
    public List<T> GetAll(params Expression<Func<T, object?>>[] includes)
    {
        using var db = new BiletSatisContext();
        IQueryable<T> query = db.Set<T>();
        foreach (var include in includes)
            query = query.Include(include);
        return query.ToList();
    }

    public T? GetById(int id)
    {
        using var db = new BiletSatisContext();
        return db.Set<T>().Find(id);
    }

    public void Add(T entity)
    {
        using var db = new BiletSatisContext();
        db.Set<T>().Add(entity);
        db.SaveChanges();
    }

    public void Update(T entity)
    {
        using var db = new BiletSatisContext();
        db.Entry(entity).State = EntityState.Modified;
        db.SaveChanges();
    }

    public void Delete(T entity)
    {
        using var db = new BiletSatisContext();
        db.Entry(entity).State = EntityState.Deleted;
        db.SaveChanges();
    }
}