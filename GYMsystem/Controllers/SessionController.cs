using GYMsystem.Bll.Services.Interfaces;
using GYMsystem.Bll.ViewModels.Session;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace GYMsystem.Controllers
{
    [Authorize(Roles = "SuperAdmin")]
    public class SessionController : Controller
    {
        private readonly ISessionServices _sessionServices;

        public SessionController(ISessionServices sessionServices)
        {
            _sessionServices = sessionServices;
        }
        [HttpGet]
        public async Task<IActionResult> Index(CancellationToken ct = default)
        {

            var resulte = await _sessionServices.GetAllSessionAsync(ct);
            return View(resulte);
        }
        [HttpGet]
        public async Task<IActionResult> Create(CancellationToken ct)
        {
            ViewBag.trainers = new SelectList(await _sessionServices.GetAllTrainers(ct), "Id", "Name");
            ViewBag.categories = new SelectList(await _sessionServices.GetAllCategory(ct), "Id", "CategoryName");
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Create(CreateSessionViewModel model, CancellationToken ct = default)
        {
            if (ModelState.IsValid)
            {
                var resulte = await _sessionServices.CreateSessionAsync(model, ct);
                if (resulte.success)
                {
                    TempData["SuccessMessage"] = "Session created successfully!";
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
        public async Task<IActionResult> Detail(int id, CancellationToken ct = default)
        {
            var resulte = await _sessionServices.GetSessionDetailsByIdAsync(id, ct);
            if (resulte.success)
            {



                return View(resulte.Value);
            }
            else
            {
                TempData["ErrorMessage"] = resulte.error;
                return RedirectToAction("Index");
            }
        }
        [HttpGet]
        public async Task<IActionResult> Edit(int id, CancellationToken ct = default)
        {
            var resulte = await _sessionServices.GetSessionToUpdateByIdAsync(id, ct);
            if (resulte.success)
            {
                ViewBag.trainers = new SelectList(await _sessionServices.GetAllTrainers(ct), "Id", "Name");
                return View(resulte.Value);
            }
            else
                TempData["ErrorMessage"] = resulte.error;
            return RedirectToAction("Index");


        }
        [HttpPost]
        public async Task<IActionResult> Edit(int id, SessionToUpdateViewModel model, CancellationToken ct = default)
        {
            if (!ModelState.IsValid) return View(model);

            var resulte = await _sessionServices.UpdateSessionAsync(id, model, ct);
            if (resulte.success)
            {
                TempData["SuccessMessage"] = "Session updated successfully!";
                return RedirectToAction("Index");
            }
            else
            {
                TempData["ErrorMessage"] = resulte.error;
                return View(model);
            }


        }
        [HttpGet]
        public async Task<IActionResult> Delete(int id, CancellationToken ct = default)
        {
            var resulte = await _sessionServices.GetSessionDetailsByIdAsync(id, ct);
            if (resulte.success)
            {
                return View(resulte.Value);
            }
            else
            {
                TempData["ErrorMessage"] = resulte.error;
                return RedirectToAction("Index");
            }
        }
        [HttpPost]
        public async Task<IActionResult> DeleteConfirmed(int id, CancellationToken ct = default)
        {
            var resulte = await _sessionServices.DeleteSessionAsync(id, ct);
            if (resulte.success)
            {
                TempData["SuccessMessage"] = "Session deleted successfully!";
            }
            else
            {
                TempData["ErrorMessage"] = resulte.error;
            }
            return RedirectToAction("Index");
        }
    }

}

