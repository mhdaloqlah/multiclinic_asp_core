using System.Linq.Expressions;


namespace Clinic.DataAccess.Repository.IRepository
{
    public interface IRepository<T> where T : class
    {
        IEnumerable<T> All();


        T GetById(int id);
        bool Add(T entity);
        bool Delete(int id);
        bool Update(T entity);
        IEnumerable<T> Find(Expression<Func<T, bool>> predicate);
        IEnumerable<T> GetIncludes(params Expression<Func<T, object>>[] includes);
        IQueryable<T> GetAllWithIncludes(params Expression<Func<T, object>>[] includeExpressions);
        bool Remove(T entity);

    }
}
