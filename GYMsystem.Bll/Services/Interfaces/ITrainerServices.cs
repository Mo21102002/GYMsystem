using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using GymManagementSystem.BLL.ViewModels.MemberViewModels;
using GYMsystem.Bll.Common;
using GYMsystem.Bll.ViewModels.Trainers;

namespace GYMsystem.Bll.Services.Interfaces
{
    public interface ITrainerServices
    {
        Task<IEnumerable<TrainerViewModel>> GetAllTrainersAsync(CancellationToken ct);
        Task<Resulte> CreateTrainerAsync(CreateTrainerViewModel model, CancellationToken ct);
        Task<TrainerViewModel?> GetTrainerDetailsAsync(int trainerid, CancellationToken ct);
        Task<TrainerToUpdateViewModel> GetTrainerToUpdateAsync(int trainerid, CancellationToken ct);
        Task<Resulte> UpdateTrainerAsync(int trainerid, TrainerToUpdateViewModel model, CancellationToken ct);
        Task<Resulte> DeleteTrainerAsync(int trainerid, CancellationToken ct);
    }
}
