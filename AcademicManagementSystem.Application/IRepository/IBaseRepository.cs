using System;
using System.Collections.Generic;
using System.Linq.Expressions;
using System.Text;
using System.Xml.Schema;

namespace AcademicManagementSystem.Application.IRepository
{
    public interface IBaseRepository<T> where T: class
    {
        Task<IEnumerable<T>> GetAllAsync();
        Task<T> GetById(Guid id);
        Task<T> GetById(long id);
        Task<IQueryable<T>> FindByAsync(Expression<Func<T, bool>> expression); 
        Task<bool> Exist(Expression<Func<T, bool>> expression);

        Task AddAsync(T entity);
        Task UpdateAsync(T entity);
        Task DeleteAsync(T entity);

        Task<int> SaveChangesAsync();
        Task<int> SaveChangesAsync(CancellationToken cancellationToken);


    }
}
