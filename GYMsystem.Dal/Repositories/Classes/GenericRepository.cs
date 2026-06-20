 using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;
using GYMsystem.Dal.Models;
using GYMsystem.Dal.Repositories.Iterfaces;
using GYMsystem.DbContext;
using Microsoft.EntityFrameworkCore;

namespace GYMsystem.Dal.Repositories.Classes
{
    public class GenericRepository<TEntity> : IGenericRepository<TEntity> where TEntity : BaseEntity, new()
    {
        private readonly GYMDbcontext _context;
        private readonly DbSet<TEntity> _dbSet;
        public GenericRepository(GYMDbcontext context) 
        { 
            _context = context;
            _dbSet = _context.Set<TEntity>();

        }

        public async Task<IEnumerable<TEntity>> GetAll(bool trackink = false, CancellationToken ct = default)
         =>trackink ? await _dbSet.ToListAsync(ct) : await _dbSet.AsNoTracking().ToListAsync(ct);
        

        public async Task<TEntity?> GetById(int id, CancellationToken ct = default)
          =>await _dbSet.FindAsync(id,ct);

        public void Add(TEntity entity)
        {
            _context.Set<TEntity>().Add(entity);
        }
        public  void Update(TEntity entity)
        {
            _context.Set<TEntity>().Update(entity);
        }
        public void Delete(TEntity entity)
        {
            _context.Set<TEntity>().Remove(entity);
        }

        //async Task<int> IGenericRepository<TEntity>.AddAsync(TEntity entity, CancellationToken ct)
        //{
        //    await _context.Set<TEntity>().AddAsync(entity, ct);
        //    return await _context.SaveChangesAsync(ct);
        //}

        public async Task<bool> AnyAsync(Expression<Func<TEntity, bool>> bredicate, CancellationToken ct = default)
        {
           return await _context.Set<TEntity>().AnyAsync(bredicate,ct);
        }

        public async Task<TEntity?> FirstOrDefaultAsync(Expression<Func<TEntity, bool>> bredicate, CancellationToken ct = default)
        {
            return await _context.Set<TEntity>().FirstOrDefaultAsync(bredicate, ct);
        }
    }
}
