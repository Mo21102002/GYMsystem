using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using GYMsystem.Dal.Models;

namespace GYMsystem.Dal.Repositories.Iterfaces
{
    public interface ISessionRepository : IGenericRepository<Session>
    {
      Task<IEnumerable<Session>>  GetAllSessionWithTrainerAndCategory(CancellationToken ct = default);
      Task<int> GetCountBookSlotsAsync(int sessionId, CancellationToken ct = default);
        Task<Session?> GetSessionDetailsByIdAsync(int sessionId, CancellationToken ct = default);
    }
}
