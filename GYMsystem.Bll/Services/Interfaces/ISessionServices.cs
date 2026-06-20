using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using GYMsystem.Bll.Common;
using GYMsystem.Bll.ViewModels.Session;
using GYMsystem.Dal.Models;

namespace GYMsystem.Bll.Services.Interfaces
{
    public interface ISessionServices
    {
        Task<IEnumerable<SessionViewModel>> GetAllSessionAsync(CancellationToken ct);
        Task<Resulte> CreateSessionAsync(CreateSessionViewModel model, CancellationToken ct);
        Task<IEnumerable<TrainerViewModels>> GetAllTrainers(CancellationToken ct = default);
        Task<IEnumerable<CategoryViewModel>> GetAllCategory(CancellationToken ct = default);
        Task<Resulte<SessionViewModel>> GetSessionDetailsByIdAsync(int SessionId, CancellationToken ct);
        Task<Resulte<SessionToUpdateViewModel>> GetSessionToUpdateByIdAsync(int SessionId, CancellationToken ct);
        Task<Resulte> UpdateSessionAsync(int SessionId, SessionToUpdateViewModel model, CancellationToken ct);
        Task<Resulte> DeleteSessionAsync(int SessionId, CancellationToken ct);
    }
}
