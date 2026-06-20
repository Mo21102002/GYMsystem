using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.WebSockets;
using System.Text;
using System.Threading.Tasks;
using AutoMapper;
using GYMsystem.Bll.Common;
using GYMsystem.Bll.Services.Interfaces;
using GYMsystem.Bll.ViewModels.Session;
using GYMsystem.Dal;
using GYMsystem.Dal.Models;
using GYMsystem.Dal.Models.Enums;

namespace GYMsystem.Bll.Services.Classes
{
    public class SessionServices : ISessionServices
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public SessionServices(IUnitOfWork unitOfWork,IMapper mapper) 
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        public async Task<Resulte> CreateSessionAsync(CreateSessionViewModel model, CancellationToken ct)
        {
            if(model.StartDate >= model.EndDate)
            {
                return Resulte.Validation("EndDate must be after StartDate");
            }
            if(model.StartDate < DateTime.Now)
            {
                return Resulte.Validation("StartDate Mast Be In The Future");
            }
            if(model.Capacity <= 0 || model.Capacity >25)
            {
                return Resulte.Validation("Capacity Must Be Between 1 And 25");
            }
           var trainer = await _unitOfWork.GetRepository<Trainer>().GetById(model.TrainerId, ct);
            if(trainer is  null) return Resulte.NoFound($"Trainer With Id {trainer.Id} not found"); 
            var category = await _unitOfWork.GetRepository<Category>().GetById(model.CategoryId, ct);
            if (category is null) return Resulte.NoFound($"Category With Id {model.CategoryId} not found"); ;
            var IsValid = Enum.TryParse<Specialties>(category.CategoryName, out var categorySpecialty);
            if(!IsValid || categorySpecialty != trainer.specialties)
            {
                return Resulte.Validation("Can not Create Session With This Trainer Because His specialties");
            }
            var session = _mapper.Map<Session>(model);
            _unitOfWork.GetRepository<Session>().Add(session);
            var count = await _unitOfWork.SaveChangesAsync(ct);
            return count > 0? Resulte.Ok() : Resulte.Fail("Faild To Create Session");
        }

       

        public async Task<IEnumerable<SessionViewModel>> GetAllSessionAsync(CancellationToken ct)
        {
         var Sessions = await  _unitOfWork.SessionRepository.GetAllSessionWithTrainerAndCategory( ct);

            //var MappingSessions = Sessions.Select(s => new SessionViewModel
            //{
            //    Id = s.Id,
            //    Capacity = s.Capacity,
            //    CategoryName = s.Category.CategoryName,
            //    TrainerName = s.Trainer.Name,
            //    Description = s.Description,
            //    StartDate = s.StartDate,
            //    EndDate = s.EndDate,

            //});
            var MappingSessions =  _mapper.Map<IEnumerable<SessionViewModel>>(Sessions);
            foreach (var Session in MappingSessions) 
            {
                Session.AvailableSlots = Session.Capacity - await _unitOfWork.SessionRepository.GetCountBookSlotsAsync(Session.Id, ct);
            }

            return MappingSessions;

        }

        public async Task<IEnumerable<TrainerViewModels>> GetAllTrainers(CancellationToken ct = default)
        {
           var trainers = await  _unitOfWork.GetRepository<Trainer>().GetAll(false,ct);
            return _mapper.Map<IEnumerable<TrainerViewModels>>(trainers);
        }

        public async Task<IEnumerable<CategoryViewModel>> GetAllCategory(CancellationToken ct = default)
        {
            var categories = await _unitOfWork.GetRepository<Category>().GetAll(false, ct);
            return _mapper.Map<IEnumerable<CategoryViewModel>>(categories);
        }

        public async Task<Resulte<SessionViewModel>> GetSessionDetailsByIdAsync(int SessionId, CancellationToken ct)
        {
          var session = await _unitOfWork.SessionRepository.GetSessionDetailsByIdAsync(SessionId, ct);

            if(session is null) return Resulte<SessionViewModel>.NoFound($"Session With Id {SessionId} Not Found");

           var MapSession = _mapper.Map<SessionViewModel>(session);
            MapSession.AvailableSlots = session.Capacity - await _unitOfWork.SessionRepository.GetCountBookSlotsAsync(session.Id, ct);
            return Resulte<SessionViewModel>.Ok(MapSession);
        }

        public async Task<Resulte<SessionToUpdateViewModel>> GetSessionToUpdateByIdAsync(int SessionId, CancellationToken ct)
        {
           var session = await _unitOfWork.GetRepository<Session>().GetById(SessionId, ct);
            if(session is null) return Resulte<SessionToUpdateViewModel>.NoFound($"Session With Id {SessionId} Not Found");
            if(session.StartDate <= DateTime.Now) return Resulte<SessionToUpdateViewModel>.Fail("Can Not Update Session After Start Date");

            var bookingCount = await _unitOfWork.SessionRepository.GetCountBookSlotsAsync(session.Id, ct);
            if (bookingCount > 0) return Resulte<SessionToUpdateViewModel>.Fail("Can Not Update Session Because There Are Bookings For This Session");
            var MapSession = _mapper.Map<SessionToUpdateViewModel>(session);
            return Resulte<SessionToUpdateViewModel>.Ok(MapSession);
        }

        public async Task<Resulte> UpdateSessionAsync(int SessionId, SessionToUpdateViewModel model, CancellationToken ct)
        {
            var session = await _unitOfWork.GetRepository<Session>().GetById(SessionId, ct);
            if (session is null) return Resulte.NoFound($"Session With Id {SessionId} Not Found");
            if (session.StartDate <= DateTime.Now) return Resulte.Fail("Can Not Update Session After Start Date");

            var bookingCount = await _unitOfWork.SessionRepository.GetCountBookSlotsAsync(session.Id, ct);
            if (bookingCount > 0) return Resulte.Fail("Can Not Update Session Because There Are Bookings For This Session");

            if (model.StartDate >= model.EndDate) return Resulte.Validation("EndDate must be after StartDate");

            if(model.StartDate < DateTime.Now) return Resulte.Validation("StartDate Mast Be In The Future");

            var trainer = await _unitOfWork.GetRepository<Trainer>().GetById(model.TrainerId, ct);
            if (trainer is null) return Resulte.NoFound($"Trainer With Id {trainer.Id} not found");
            var category = await _unitOfWork.GetRepository<Category>().GetById(session.CategoryId, ct);
            if (category is null) return Resulte.NoFound($"Category With Id {session.CategoryId} not found"); ;
            var IsValid = Enum.TryParse<Specialties>(category.CategoryName, out var categorySpecialty);
            if (!IsValid || categorySpecialty != trainer.specialties)
            {
                return Resulte.Validation("Can not Create Session With This Trainer Because His specialties");
            }
            session.StartDate = model.StartDate;
            session.EndDate = model.EndDate;
            session.Description = model.Description;
            session.TrainerId = model.TrainerId;
            session.UpdatedAt = DateTime.Now;

            _unitOfWork.SessionRepository.Update(session);
            var count = await _unitOfWork.SaveChangesAsync(ct);
            return count > 0 ? Resulte.Ok() : Resulte.Fail("Faild To Update Session");


        }

        public async Task<Resulte> DeleteSessionAsync(int SessionId, CancellationToken ct)
        {
            var session = await _unitOfWork.GetRepository<Session>().GetById(SessionId, ct);
            if (session is null) return Resulte.NoFound($"Session With Id {SessionId} Not Found");
            if (session.EndDate >= DateTime.Now) return Resulte.Fail("Can Not Delete Session After End Date");

            var bookingCount = await _unitOfWork.SessionRepository.GetCountBookSlotsAsync(session.Id, ct);
            if (bookingCount > 0) return Resulte.Fail("Can Not Update Session Because There Are Bookings For This Session");

            _unitOfWork.GetRepository<Session>().Delete(session);
            var count = await _unitOfWork.SaveChangesAsync(ct);
            return count > 0 ? Resulte.Ok() : Resulte.Fail("Faild To Delete Session");
        }
    }
}
 