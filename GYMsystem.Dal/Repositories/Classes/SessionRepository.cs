using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using GYMsystem.Dal.Models;
using GYMsystem.Dal.Repositories.Iterfaces;
using GYMsystem.DbContext;
using Microsoft.EntityFrameworkCore;

namespace GYMsystem.Dal.Repositories.Classes
{
    public class SessionRepository : GenericRepository<Session>, ISessionRepository
    {
        private readonly GYMDbcontext _context;

        public SessionRepository(GYMDbcontext context) : base(context)
        {
            _context = context;
        }

        

        public async Task<IEnumerable<Session>> GetAllSessionWithTrainerAndCategory(CancellationToken ct = default)
        {
            return await _context.Sessions.AsNoTracking().Include(s => s.Trainer).Include(s => s.Category).ToArrayAsync(ct);
        }

        public async Task<int> GetCountBookSlotsAsync(int sessionId, CancellationToken ct = default)
        {
           return await _context.Sessions.AsNoTracking().CountAsync(B => B.Id == sessionId);
        }

        public async Task<Session?> GetSessionDetailsByIdAsync(int sessionId, CancellationToken ct = default)
        {
          return await _context.Sessions.AsNoTracking().Include(s => s.Trainer).Include(s => s.Category).FirstOrDefaultAsync(s => s.Id == sessionId, ct);
           
        }
    }
}
