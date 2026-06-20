using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;
using GYMsystem.Dal.Models;

namespace GYMsystem.Dal.Repositories.Iterfaces
{
    public interface IGenericRepository<TEntity> where TEntity : BaseEntity, new()
    {
        Task<IEnumerable<TEntity>> GetAll(bool trackink = false, CancellationToken ct = default);
        Task<TEntity?> GetById(int id, CancellationToken ct = default);
        void Add(TEntity entity );
        void Update(TEntity entity );
        void Delete(TEntity entity );
        Task<bool> AnyAsync(Expression<Func<TEntity, bool>> bredicate,CancellationToken ct = default);
        Task<TEntity?> FirstOrDefaultAsync(Expression<Func<TEntity, bool>> bredicate, CancellationToken ct = default);
    }
}
