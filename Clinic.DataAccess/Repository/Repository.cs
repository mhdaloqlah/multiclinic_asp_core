using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Clinic.Models.ViewModels;
using Clinic.DataAccess.Repository.IRepository;

namespace Clinic.DataAccess.Repository
{
    public class Repository<T> : IRepository<T> where T : class
    {
        protected ClinicDBContext context;
        internal DbSet<T> dbSet;
        protected readonly ILogger _logger;

        public Repository(ClinicDBContext context, ILogger logger)
        {
            this.context = context;
            dbSet = context.Set<T>();
            _logger = logger;
        }


        IEnumerable<T> IRepository<T>.All()
        {
            return dbSet.ToList();
        }

        T IRepository<T>.GetById(int id)
        {
            return dbSet.Find(id);
        }

        bool IRepository<T>.Add(T entity)
        {
            dbSet.Add(entity);
            return true;
        }

        bool IRepository<T>.Delete(int id)
        {
            var entity = dbSet.Find(id);

            dbSet.Remove(entity);
            return true;
        }

        public bool Update(T entity)
        {
            dbSet.Attach(entity);
            context.Entry(entity).State = EntityState.Modified;
            return true;
        }

        IEnumerable<T> IRepository<T>.Find(Expression<Func<T, bool>> predicate)
        {
            return dbSet.Where(predicate).ToList();
        }



        IEnumerable<T> IRepository<T>.GetIncludes(params Expression<Func<T, object>>[] includes)
        {


            IQueryable<T> query = dbSet.Include(includes[0]);
            foreach (var include in includes.Skip(1))
            {
                query = query.Include(include);
            }
            return query.ToList();
        }

        public IQueryable<T> GetAllWithIncludes(params Expression<Func<T, object>>[] includeExpressions)
        {

            IQueryable<T> set = dbSet;

            foreach (var includeExpression in includeExpressions)
            {
                set = set.Include(includeExpression);
            }

            return set;
        }

        public bool Remove(T entity)
        {

            dbSet.Remove(entity);
            return true;
        }


    }
}
