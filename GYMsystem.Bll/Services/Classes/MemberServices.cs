using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AutoMapper;
using GymManagementSystem.BLL.ViewModels.MemberViewModels;
using GYMsystem.Bll.Common;
using GYMsystem.Bll.Services.Attachment;
using GYMsystem.Bll.Services.Interfaces;
using GYMsystem.Dal;
using GYMsystem.Dal.Models;
using GYMsystem.Dal.Repositories.Classes;
using GYMsystem.Dal.Repositories.Iterfaces;

namespace GYMsystem.Bll.Services.Classes
{
    public class MemberServices : IMemberServices
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        private readonly IAttachmentSevices _attachmentSevices;

        public MemberServices(
             IUnitOfWork unitOfWork,
            IMapper mapper,
            IAttachmentSevices  attachmentSevices
            ) 
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
            _attachmentSevices = attachmentSevices;
        }
        public async Task<Resulte> CreateMemberAsync(CreateMemberViewModel model, CancellationToken ct)
        {
           
            

            var emailExists = await _unitOfWork.GetRepository<Member>().AnyAsync(M => M.Email == model.Email, ct);

            var phoneExists = await _unitOfWork.GetRepository<Member>().AnyAsync(M => M.PhoneNumber == model.Phone, ct);

            if (emailExists || phoneExists)
            {
                return Resulte.Validation("Email Or PhonNumber already exists");
            }

            //var member = new Member()
            //{
            //    Name = model.Name,
            //    Email = model.Email,
            //    PhoneNumber = model.Phone,
            //    gender = model.Gender,
            //    Address = new Address()
            //    {
            //        Street = model.Street,
            //        City = model.City,
            //        BuildingNumber = model.BuildingNumber,

            //    },
            //    HealthRecort = new HealthRecort()
            //    {
            //        Height = model.HealthRecordViewModel.Height,
            //        Weight = model.HealthRecordViewModel.Weight,
            //        BloodType = model.HealthRecordViewModel.BloodType,
            //        note = model.HealthRecordViewModel.Note
            //    }
            //};

            var fileName = await _attachmentSevices.UploadAsync(model.PhotoFile.OpenReadStream(), "MembersPicture", model.PhotoFile.FileName, ct);

            if (string.IsNullOrWhiteSpace(fileName))
                return Resulte.Fail("Failed To Upload Photo");


           var member =  _mapper.Map<Member>(model);

            member.Photo = fileName;

            _unitOfWork.GetRepository<Member>().Add(member);
           var count = await _unitOfWork.SaveChangesAsync(ct);
            if (count > 0)
                return Resulte.Ok();
            else
            {
                _attachmentSevices.Delete("MembersPicture", fileName);
                return Resulte.Fail("Failed to create member");
            }

        }

        public async Task<Resulte> DeleteMemberAsync(int memberid, CancellationToken ct)
        {
            var member = await _unitOfWork.GetRepository<Member>().GetById(memberid, ct);

            if (member == null)
                return Resulte.NoFound("Member not found");

            var hasFutureSession = await _unitOfWork.GetRepository<Booking>().AnyAsync(B => B.MemberId == memberid && B.Session.StartDate > DateTime.Now, ct);
            if (hasFutureSession)
                return Resulte.Validation("Cannot delete member because there are upcoming sessions.");

             _unitOfWork.GetRepository<Member>().Delete(member);
            var count = await _unitOfWork.SaveChangesAsync(ct);
            return count > 0 ? Resulte.Ok() : Resulte.Fail("Failed to delete member."); ;
        }

        public async Task<IEnumerable<MemberViewModel>> GetAllMemberAsync(CancellationToken ct)
        {
           var members= await _unitOfWork.GetRepository<Member>().GetAll(ct: ct);
            //var membersViewModel = new List<MemberViewModel>();
            //foreach (var member in members)
            //{
            //    var memberViewModel = new MemberViewModel()
            //    {
            //        Id = member.Id,
            //        Name = member.Name,
            //        Photo = member.Photo,
            //        Phone = member.PhoneNumber,
            //        Email = member.Email,
            //        Gender = member.gender.ToString()
            //    };
            //    membersViewModel.Add(memberViewModel);
            //}
          //var membersViewModel =  members.Select(member => new MemberViewModel

          //  {
          //      Id = member.Id,
          //      Name = member.Name,
          //      Photo = member.Photo,
          //      Phone = member.PhoneNumber,
          //      Email = member.Email,
          //      Gender = member.gender.ToString()

          //  });
          var membersViewModel = _mapper.Map< IEnumerable<MemberViewModel>>(members);
            return membersViewModel;


        }

        public async Task<MemberViewModel?> GetMemberDetailsAsync(int memberid, CancellationToken ct)
        {
          var member = await _unitOfWork.GetRepository<Member>().GetById(memberid, ct);
            if (member == null)
            {
                return null;
            }

            //var model = new MemberViewModel()
            //{
            //    Photo = member.Photo,
            //    Name = member.Name,
            //    Email = member.Email,
            //    Phone = member.PhoneNumber,
            //    Gender = member.gender.ToString(),
            //    DateOfBirth = member.DateofBirth.ToString(),
            //    Address = $"{member.Address.BuildingNumber} - {member.Address.Street} - {member.Address.City}",

            //};
            var model = _mapper.Map<MemberViewModel>(member);
            var activMemberShip = await _unitOfWork.GetRepository<MemberShip>().FirstOrDefaultAsync(M => M.MemberId == memberid && M.EndDate>DateTime.UtcNow,ct);
            if (activMemberShip is not null)
            {
                model.Phone = activMemberShip.Plan.Name;
                model.MembershipStartDate = activMemberShip.CreatedAt.ToString();
                model.MembershipEndDate = activMemberShip.EndDate.ToString();
            }

            return model;
        }

        public async Task<HealthRecordViewModel?> GetMemberHealthRecordAsync(int memberid, CancellationToken ct)
        {
          var healthRecort = await _unitOfWork.GetRepository<HealthRecort>().FirstOrDefaultAsync(H => H.MemberId == memberid, ct);
            if (healthRecort == null)
            {
                return null;
            }
            //var model = new HealthRecordViewModel()
            //{
            //    Height = healthRecort.Height,
            //    Weight = healthRecort.Weight,
            //    BloodType = healthRecort.BloodType,
            //    Note = healthRecort.note
            //};
            var model = _mapper.Map<HealthRecordViewModel>(healthRecort);
            return model;
        }

        public async Task<MemberToUpdateViewModel> GetMemberToUpdateAsync(int memberid, CancellationToken ct) 
        {
          var member = await _unitOfWork.GetRepository<Member>().GetById(memberid, ct);
            if (member == null)
            {
                return null;
            }
            //var model = new MemberToUpdateViewModel()
            //{
            //    Name = member.Name,
            //    Photo = member.Photo,
            //    Email = member.Email,
            //    Phone = member.PhoneNumber,
            //    City = member.Address.City,
            //    Street = member.Address.Street,
            //    BuildingNumber = member.Address.BuildingNumber,
            //};
            var model = _mapper.Map<MemberToUpdateViewModel>(member);
            return model;

        }

        //public async Task<bool> UpdateMemberAsync(int memberid, CreateMemberViewModel model, CancellationToken ct)
        //{
        //    var member = await _membersRepository.GetById(memberid, ct);
        //    if (member == null)
        //    {
        //        return false;
        //    }
        //    var emailExists = await _membersRepository.AnyAsync(M => M.Email == model.Email, ct);

        //    var phoneExists = await _membersRepository.AnyAsync(M => M.PhoneNumber == model.Phone, ct);

        //    if (emailExists || phoneExists)
        //    {
        //        return false;
        //    }
        //    member.Email = model.Email;
        //    member.PhoneNumber = model.Phone;
        //    member.Address.BuildingNumber = model.BuildingNumber;
        //    member.Address.Street = model.Street;
        //    member.Address.City = model.City;
            
        //   var count = await _membersRepository.UpdateAsync(member);
        //    return count > 0;

        //}

        public async Task<Resulte> UpdateMemberAsync(int memberid, MemberToUpdateViewModel model, CancellationToken ct)
        {
            var member = await _unitOfWork.GetRepository<Member>().GetById(memberid, ct);

            if (member == null)
                return   Resulte.NoFound("Member not found");

            if (member.Address == null)
                member.Address = new Address();

            var emailExists = await _unitOfWork.GetRepository<Member>().AnyAsync(
                M => M.Email == model.Email && M.Id != memberid, ct);

            var phoneExists = await _unitOfWork.GetRepository<Member>().AnyAsync(
                M => M.PhoneNumber == model.Phone && M.Id != memberid, ct);

            if (emailExists || phoneExists)
                return Resulte.Validation("Email Or PhonNumber already exists");

            member.Email = model.Email;
            member.PhoneNumber = model.Phone;
            member.Address.BuildingNumber = model.BuildingNumber;
            member.Address.Street = model.Street;
            member.Address.City = model.City;

            _unitOfWork.GetRepository<Member>().Update(member);
            var count = await _unitOfWork.SaveChangesAsync(ct);
            return count > 0? Resulte.Ok() : Resulte.Fail("Failed to update member");
        }
    }
}
