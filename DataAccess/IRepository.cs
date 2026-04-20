using DM;
using System.Linq.Expressions;

namespace DataAccess
{
    public interface IRepository<T> where T : BaseDM
    {
        T? Find(object id);

        T? First();

        List<T> Where(Expression<Func<T, bool>> predicate);

        IQueryable<T> Query();

        //IQueryable<T> Find(DateTime dateTime);

        //IQueryable<T> Find(string prop, object propValue);

        T? FirstOrDefault(Expression<Func<T, bool>> predicate);
        
        T Insert(T entity);

        //IEnumerable<T> Insert(IEnumerable<T> entities);

        T Update(T entity);

        //bool Update(IEnumerable<T> entities);

        //void Delete(object id);

        T Delete(T entity);

        //void Delete(IEnumerable<T> entities);

        IQueryable<T> Table { get; }

        /*IQueryable<T> TableNoTracking { get; }*/

        //DateTime GetDbTime();

        //int SaveChanges();

        IQueryable<T> AsQueryable { get; }

        void DetectChanges();
    }
}
