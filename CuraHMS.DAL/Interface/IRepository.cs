using System;
using System.Collections.Generic;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace CuraHMS.DAL.Interface
{
    public interface IRepository<T> where T : class
    {
        bool HasIdentityInsert { get; set; }

        #region "Sync Calls"

        T Create(T entity);
        bool BulkImport(List<T> entities);
        int Update(T entity);
        int Delete(int id);
        int Delete(Guid id);
        int SoftDelete(int id);
        int SoftDelete(Guid id);
        bool Any(Expression<Func<T, bool>> predicatExpression);
        IEnumerable<T> GetAll();
        T GetById(int id);
        T GetById(long id);
        T GetById(Guid id);
        T FirstOrDefault(Expression<Func<T, bool>> predicatExpression);
        IEnumerable<T> Find(Expression<Func<T, bool>> predicatExpression);

        #endregion

        #region "Async Calls"

        Task<T> CreateAsync(T entity);
        Task BulkImportAsync(List<T> entities);
        Task<int> UpdateAsync(T entity);
        Task<int> DeleteAsync(int id);
        Task<int> DeleteAsync(Guid id);
        Task<int> SoftDeleteAsync(int id);
        Task<int> SoftDeleteAsync(Guid id);
        Task<bool> AnyAsync(Expression<Func<T, bool>> predicatExpression);
        Task<IEnumerable<T>> GetAllAsync();
        Task<T> GetByIdAsync(int id);
        Task<T> GetByIdAsync(long id);
        Task<T> GetByIdAsync(Guid id);
        Task<T> FirstOrDefaultAsync(Expression<Func<T, bool>> predicatExpression);
        Task<IEnumerable<T>> FindAsync(Expression<Func<T, bool>> predicatExpression);

        #endregion
    }
}
