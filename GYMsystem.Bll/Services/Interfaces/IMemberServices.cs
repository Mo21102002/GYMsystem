using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using GymManagementSystem.BLL.ViewModels.MemberViewModels;
using GYMsystem.Bll.Common;
using GYMsystem.Dal.Models;

namespace GYMsystem.Bll.Services.Interfaces
{ 
    public interface IMemberServices
    {
        Task<IEnumerable<MemberViewModel>>GetAllMemberAsync(CancellationToken ct);
        Task<MemberViewModel?> GetMemberDetailsAsync(int memberid, CancellationToken ct);
        Task<HealthRecordViewModel?> GetMemberHealthRecordAsync(int memberid, CancellationToken ct);
        Task<Resulte> CreateMemberAsync(CreateMemberViewModel model, CancellationToken ct);
        Task<MemberToUpdateViewModel> GetMemberToUpdateAsync(int memberid, CancellationToken ct);
        Task<Resulte> UpdateMemberAsync(int memberid, MemberToUpdateViewModel model, CancellationToken ct);
        Task<Resulte> DeleteMemberAsync(int memberid,  CancellationToken ct);
    }
}
