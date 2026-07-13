using GymManagementSystem.BLL.ViewModels.MemberViewModels;
using GYMsystem.Bll.Services.Interfaces;
using GYMsystem.Bll.ViewModels.Trainers;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace GYMsystem.Controllers
{
    [Authorize(Roles = "SuperAdmin")]
    public class TrainerController : Controller
    {
        private readonly ITrainerServices _trainerRepository;

        public TrainerController(ITrainerServices trainerServices)
        {
            _trainerRepository = trainerServices;
        }

        [HttpGet]
        public async Task<IActionResult> Index(CancellationToken ct)
        {
            var trainers = await _trainerRepository.GetAllTrainersAsync(ct);

            return View(trainers);
        }

        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Create(CreateTrainerViewModel model, CancellationToken ct)
        {

            if (ModelState.IsValid)
            {
                var resulte = await _trainerRepository.CreateTrainerAsync(model, ct);
                if (resulte.success)
                {
                    TempData["SuccessMessage"] = "Trainer created successfully!";
                }
                else
                {
                    TempData["ErrorMessage"] = resulte.error;
                }

                return RedirectToAction("Index");
            }


            return View(model);


        }

        [HttpGet]
        public async Task<IActionResult> Details(int id, CancellationToken ct)
        {
            var resulte = await _trainerRepository.GetTrainerDetailsAsync(id, ct);
            if (resulte is null)
            {
                TempData["ErrorMessage"] = "trainer not found.";
                return RedirectToAction("Index");
            }
            return View(resulte);
        }

        [HttpGet]
        public async Task<IActionResult> Edit(int id, CancellationToken ct)
        {
            var result = await _trainerRepository.GetTrainerToUpdateAsync(id, ct);

            if (result is null)
            {
                TempData["ErrorMessage"] = "Member not found.";
                return RedirectToAction("Index");
            }

            return View(result);
        }
        [HttpPost]
        public async Task<IActionResult> Edit(int id, TrainerToUpdateViewModel model, CancellationToken ct)
        {
            if (ModelState.IsValid)
            {
                var resulte = await _trainerRepository.UpdateTrainerAsync(id, model, ct);
                if (resulte.success)
                {
                    TempData["SuccessMessage"] = "Member Update successfully!";
                }
                else
                {
                    TempData["ErrorMessage"] = resulte.error;
                }

                return RedirectToAction("Index");
            }
            return View(model);
        }
        [HttpGet]
        public async Task<IActionResult> Delete(int id, CancellationToken ct)
        {
            var result = await _trainerRepository.GetTrainerDetailsAsync(id, ct);
            if (result is null)
            {
                TempData["ErrorMessage"] = "Member not found.";
                return RedirectToAction("Index");
            }
            return View(result);
        }
        [HttpPost]
        public async Task<IActionResult> Deleteconfirmed(int id, CancellationToken ct)
        {
            var resulte = await _trainerRepository.DeleteTrainerAsync(id, ct);
            if (resulte.success)
            {
                TempData["SuccessMessage"] = "Trainer deleted successfully!";
            }
            else
            {
                TempData["ErrorMessage"] = resulte.error;
            }
            return RedirectToAction("Index");
        }
    }
}
