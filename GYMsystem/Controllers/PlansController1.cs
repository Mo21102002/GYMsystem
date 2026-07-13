using GYMsystem.Bll.Services.Interfaces;
using GYMsystem.Bll.ViewModels.Plans;
using GYMsystem.Dal.Models;
using GYMsystem.Dal.Repositories.Iterfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace GYMsystem.Controllers
{
    [Authorize(Roles = "SuperAdmin")]
    public class PlansController : Controller
    {
        private readonly IPlanServices _planServices;

        public PlansController(IPlanServices planRepository)
        {
            _planServices = planRepository;
        }

        public async Task<IActionResult> Index(CancellationToken ct = default)
        {
            var plans = await _planServices.GetAllMemberAsync(ct: ct);
            return View(plans);
        }

        public async Task<IActionResult> Details(int id, CancellationToken ct = default)
        {
            var plan = await _planServices.GetPlanDetailsAsync(id, ct);

            if (plan == null)
                return RedirectToAction(nameof(Index));

            return View(plan);
        }
        [HttpGet]
        public async Task<IActionResult> Edit(int id, CancellationToken ct = default)
        {
            var planToUpdate = await _planServices.GetPlanToUpdateAsync(id, ct);

            if (planToUpdate == null)
                return RedirectToAction(nameof(Index));

            return View(planToUpdate);
        }
        [HttpPost]
        public async Task<IActionResult> Edit(int id, PlanToUpdateViewModel model, CancellationToken ct = default)
        {
            if (!ModelState.IsValid)
                return View(model);
            var isUpdated = await _planServices.UpdatePlanAsync(id, model, ct);
            if (!isUpdated.success)
                return View(model);
            return RedirectToAction(nameof(Index));


        }
    }
}