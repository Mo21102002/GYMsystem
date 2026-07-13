using GymManagementSystem.BLL.ViewModels.MemberViewModels;
using GYMsystem.Bll.Services.Attachment;
using GYMsystem.Bll.Services.Interfaces;
using GYMsystem.Dal.Models;
using GYMsystem.Dal.Repositories.Classes;
using GYMsystem.Dal.Repositories.Iterfaces;
using Microsoft.AspNetCore.Mvc;

namespace GYMsystem.Controllers
{
    public class MemberController : Controller
    {
        private readonly IMemberServices _memberRepository;
        private readonly IAttachmentSevices _attachmentSevices;

        public MemberController(IMemberServices memberServices,IAttachmentSevices attachmentSevices)
        {

            _memberRepository = memberServices;
            _attachmentSevices = attachmentSevices;
        }

        [HttpGet]
        public async Task<IActionResult> Picture(int id,CancellationToken ct = default)
        {
          var member = await  _memberRepository.GetMemberDetailsAsync(id, ct);
            if(member is null || string.IsNullOrWhiteSpace(member.Photo)) return NotFound();
           var resulte = _attachmentSevices.GetFileAsync("MembersPicture", member.Photo);
            if(resulte is null) return NotFound();
            return File(resulte.Value.stream,resulte.Value.cotecttype);
        }

        [HttpGet]
        public async Task<IActionResult> Index(CancellationToken ct)
        {

            var members = await _memberRepository.GetAllMemberAsync(ct);

            //ViewData["Data01"] = "Hello From ViewData"; 

            //ViewBag.Data02 = "Hello From ViewBag";

            //TempData["Data03"] = "Hello From TempData";


            return View(members);
        }

        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Create(CreateMemberViewModel model, CancellationToken ct)
        {

            if (ModelState.IsValid)
            {
                var resulte = await _memberRepository.CreateMemberAsync(model, ct);
                if (resulte.success)
                {
                    TempData["SuccessMessage"] = "Member created successfully!";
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
        public async Task<IActionResult> MemberDetails(int id, CancellationToken ct)
        {
            var resulte = await _memberRepository.GetMemberDetailsAsync(id, ct);
            if (resulte is null)
            {
                TempData["ErrorMessage"] = "Member not found.";
                return RedirectToAction("Index");
            }
            return View(resulte);

        }

        [HttpGet]
        public async Task<IActionResult> HealthRecordDetails(int id, CancellationToken ct)
        {
            var resulte = await _memberRepository.GetMemberHealthRecordAsync(id, ct);
            if (resulte is null)
            {
                TempData["ErrorMessage"] = "Health Record not found.";
                return RedirectToAction("Index");
            }
            return View(resulte);
        }

        [HttpGet]
        public async Task<IActionResult> EditMember(int id, CancellationToken ct)
        {
            var result = await _memberRepository.GetMemberToUpdateAsync(id, ct);

            if (result is null)
            {
                TempData["ErrorMessage"] = "Member not found.";
                return RedirectToAction("Index");
            }

            return View(result);
        }

        [HttpPost]
        public async Task<IActionResult> EditMember(int id, MemberToUpdateViewModel model, CancellationToken ct)
        {
            if (ModelState.IsValid)
            {
                var resulte = await _memberRepository.UpdateMemberAsync(id, model, ct);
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
            var result = await _memberRepository.GetMemberDetailsAsync(id, ct);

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
            var resulte = await _memberRepository.DeleteMemberAsync(id, ct);
            if (resulte.success)
            {
                TempData["SuccessMessage"] = "Member Delet successfully!";
            }
            else
            {
                TempData["ErrorMessage"] = resulte.error;
            }
            return RedirectToAction("Index");


        }
    }
}
