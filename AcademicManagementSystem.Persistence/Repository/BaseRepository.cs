using AcademicManagementSystem.Application.IRepository;
using AcademicManagementSystem.Persistence.Context;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq.Expressions;
using System.Text;

namespace AcademicManagementSystem.Persistence.Repository
{
    public class BaseRepository<T>(AppDbContext context): IBaseRepository<T> where T : class
    {
        public AppDbContext Context { get; } = context;

        public async Task AddAsync(T entity)=>await context.Set<T>().AddAsync(entity);
        public async Task DeleteAsync(T entity) => context.Set<T>().Remove(entity);
        public async Task<bool> Exist(Expression<Func<T, bool>> expression) =>await  context.Set<T>().AnyAsync(expression);   
        public async Task<IQueryable<T>> FindByAsync(Expression<Func<T, bool>> expression)=> context.Set<T>().Where(expression);
        public async Task<IEnumerable<T>> GetAllAsync() =>await context.Set<T>().ToListAsync();
        public async Task<T> GetById(Guid id)=>(await context.Set<T>().FindAsync(id))!;
        public  async Task<T> GetById(long id) => (await context.Set<T>().FindAsync(id))!;
        public async Task<int> SaveChangesAsync() => await context.SaveChangesAsync();
        public async Task<int> SaveChangesAsync(CancellationToken cancellationToken) =>await  context.SaveChangesAsync(cancellationToken);
        public  async Task UpdateAsync(T entity) => context.Set<T>().Update(entity);
    }
}
