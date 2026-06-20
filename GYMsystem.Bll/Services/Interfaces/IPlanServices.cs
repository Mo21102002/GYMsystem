using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using GymManagementSystem.BLL.ViewModels.MemberViewModels;
using GYMsystem.Bll.Common;
using GYMsystem.Bll.ViewModels.Plans;
using GYMsystem.Bll.ViewModels.Trainers;

namespace GYMsystem.Bll.Services.Interfaces
{
    public interface IPlanServices
    {
        Task<IEnumerable<PlanViewModel>> GetAllMemberAsync(CancellationToken ct);
        Task<PlanViewModel?> GetPlanDetailsAsync(int Planrid, CancellationToken ct);
        Task<PlanToUpdateViewModel> GetPlanToUpdateAsync(int Planeid, CancellationToken ct);
        Task<Resulte> UpdatePlanAsync(int Planid, PlanToUpdateViewModel model, CancellationToken ct);
    }
}
