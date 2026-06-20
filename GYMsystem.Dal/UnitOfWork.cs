using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using GYMsystem.Dal.Models;
using GYMsystem.Dal.Repositories.Classes;
using GYMsystem.Dal.Repositories.Iterfaces;
using GYMsystem.DbContext;

namespace GYMsystem.Dal
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly GYMDbcontext _dbcontext;
        private readonly Dictionary<string, object> _repositories = [];
        private readonly ISessionRepository _sessionRepository;
        public UnitOfWork(GYMDbcontext dbcontext, ISessionRepository sessionRepository) 
        {
            _dbcontext = dbcontext;
            _sessionRepository = sessionRepository;
        }

        public ISessionRepository SessionRepository => _sessionRepository;

        public IGenericRepository<TEntity> GetRepository<TEntity>() where TEntity : BaseEntity, new()
        {
           var typeName = typeof(TEntity).Name;
            if (_repositories.TryGetValue(typeName, out object? value))
            return value as IGenericRepository<TEntity>;

            var repo = new GenericRepository<TEntity>(_dbcontext);
            _repositories.Add(typeName, repo);
            return repo;
        }

        public async Task<int> SaveChangesAsync(CancellationToken ct = default)
        => await _dbcontext.SaveChangesAsync(ct);
    }
}
