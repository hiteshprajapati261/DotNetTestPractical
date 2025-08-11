using Core.Repository.Models;
using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore;

namespace Core.Repository
{
    public interface IRepository<TEntity> where TEntity : class
    {
        DbContext DbContext { get; }
        Task<IEnumerable<TEntity>> GetAllAsync();

        Task<PagedList> GetPagedReponseAsync(Pagination pagination,
            Expression<Func<TEntity, bool>> predicate = null,
            IQueryable<TEntity> customQuery = null,
            params Expression<Func<TEntity, object>>[] includes
            );

        Task<TEntity> GetByIdAsync(int id);
        Task AddAsync(TEntity entity);
        void Delete(TEntity entity);
        Task<int> SaveAsync();
        bool IsPropertyExist(dynamic filters, string name);
    }
}