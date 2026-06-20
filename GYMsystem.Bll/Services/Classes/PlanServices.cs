using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using GYMsystem.Bll.Common;
using GYMsystem.Bll.Services.Interfaces;
using GYMsystem.Bll.ViewModels.Plans;
using GYMsystem.Dal;
using GYMsystem.Dal.Models;
using GYMsystem.Dal.Repositories.Iterfaces;

namespace GYMsystem.Bll.Services.Classes
{
    public class PlanServices : IPlanServices
    {
        private readonly IUnitOfWork _unitOfWork;

        public PlanServices(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }
        public async Task<IEnumerable<PlanViewModel>> GetAllMemberAsync(CancellationToken ct)
        {
            var plans = await _unitOfWork.GetRepository<Plan>().GetAll(ct: ct);
            var plansViewModels = plans.Select(p => new PlanViewModel
            {
                Id = p.Id,
                Name = p.Name,
                Description = p.Description,
                DurationDays = p.DurationDays,
                Price = p.Price,
                IsActive = p.IsActive
            });
            return plansViewModels;
        }

        public async Task<PlanViewModel?> GetPlanDetailsAsync(int trainerid, CancellationToken ct)
        {
            var plan = await _unitOfWork.GetRepository<Plan>().GetById(trainerid, ct);

            if (plan == null)
            {
                return null;
            }

            var planViewModel = new PlanViewModel()
            {
                Id = plan.Id,
                Name = plan.Name,
                Description = plan.Description,
                DurationDays = plan.DurationDays,
                Price = plan.Price,
                IsActive = plan.IsActive
            };

            return planViewModel;
        }

        public async Task<PlanToUpdateViewModel> GetPlanToUpdateAsync(int Planeid, CancellationToken ct)
        {
            var plan = await _unitOfWork.GetRepository<Plan>().GetById(Planeid, ct);
            if(plan == null)
            {
                return null;
            }
            var planToUpdate = new PlanToUpdateViewModel()
            {
                Name = plan.Name,
                Description = plan.Description,
                DurationDays = plan.DurationDays,
                Price = plan.Price,
                
            };
            var activtrainerShip = await _unitOfWork.GetRepository<Plan>().FirstOrDefaultAsync(plan => plan.Id == Planeid, ct);
            return planToUpdate;
        }

        public async Task<Resulte> UpdatePlanAsync(int Planid, PlanToUpdateViewModel model, CancellationToken ct)
        {
            var plan = await _unitOfWork.GetRepository<Plan>().GetById(Planid, ct);
            if(plan == null)
            {
                return Resulte.NoFound("Plan not found");
            }



            plan.Name = model.Name;
            plan.Description = model.Description;
            plan.DurationDays = model.DurationDays;
            plan.Price = model.Price;

           _unitOfWork.GetRepository<Plan>().Update(plan);
            var count = await _unitOfWork.SaveChangesAsync(ct);
            return count > 0? Resulte.Ok(): Resulte.Fail("Failed to update plan");
        }
    }
}
