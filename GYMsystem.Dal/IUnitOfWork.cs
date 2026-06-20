using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using GYMsystem.Dal.Models;
using GYMsystem.Dal.Repositories.Iterfaces;

namespace GYMsystem.Dal
{
    public interface IUnitOfWork
    {
      IGenericRepository<TEntity>GetRepository<TEntity>() where TEntity : BaseEntity, new();
        Task<int> SaveChangesAsync(CancellationToken ct = default);
        public ISessionRepository SessionRepository { get; }

    }
}
