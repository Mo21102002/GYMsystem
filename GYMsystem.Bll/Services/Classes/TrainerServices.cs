using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using GymManagementSystem.BLL.ViewModels.MemberViewModels;
using GYMsystem.Bll.Common;
using GYMsystem.Bll.Services.Interfaces;
using GYMsystem.Bll.ViewModels.Trainers;
using GYMsystem.Dal;
using GYMsystem.Dal.Models;
using GYMsystem.Dal.Repositories.Classes;
using GYMsystem.Dal.Repositories.Iterfaces;

namespace GYMsystem.Bll.Services.Classes
{
    public class TrainerServices : ITrainerServices
    {
        private readonly IUnitOfWork _unitOfWork1;

        public TrainerServices(IUnitOfWork unitOfWork)
        {
            _unitOfWork1 = unitOfWork;
        }

        public async Task<Resulte> CreateTrainerAsync(CreateTrainerViewModel model, CancellationToken ct)
        {
            var emailExists = await _unitOfWork1.GetRepository<Trainer>().AnyAsync(T => T.Email == model.Email, ct);

            var phoneExists = await _unitOfWork1.GetRepository<Trainer>().AnyAsync(M => M.PhoneNumber == model.Phone, ct);

            if (emailExists || phoneExists)
            {
                return Resulte.Validation("Email Or PhoneNumber already exists");
            }

            var trainer = new Trainer()
            {
                Name = model.Name,
                Email = model.Email,
                PhoneNumber = model.Phone,
                gender = model.Gender,
                Address = new Address()
                {
                    Street = model.Street,
                    City = model.City,
                    BuildingNumber = model.BuildingNumber,

                },
                specialties = model.Specialties
            };
             _unitOfWork1.GetRepository<Trainer>().Add(trainer);
            var count = await _unitOfWork1.SaveChangesAsync(ct);
            return count > 0? Resulte.Ok() : Resulte.Fail("Failed to create trainer");
        }

        public async Task<Resulte> DeleteTrainerAsync(int trainerid, CancellationToken ct)
        {
            var trainer = await _unitOfWork1.GetRepository<Trainer>().GetById(trainerid, ct);
            if (trainer == null)
            {
                return Resulte.NoFound("Trainer not found");
            }
           _unitOfWork1.GetRepository<Trainer>().Delete(trainer);
            var count = await _unitOfWork1.SaveChangesAsync(ct);
            return count > 0 ? Resulte.Ok() : Resulte.Fail("Failed to create trainer");
        }

        public async Task<IEnumerable<TrainerViewModel>> GetAllTrainersAsync(CancellationToken ct)
        {
            var trainers = await _unitOfWork1.GetRepository<Trainer>().GetAll(ct : ct);

            var trainerViewModels = trainers.Select(t => new TrainerViewModel
            {
                Id = t.Id,
                Name = t.Name,
                Email = t.Email,
                Phone = t.PhoneNumber,
                Specialties = t.specialties
            });

            return trainerViewModels;
        }

        public async Task<TrainerViewModel?> GetTrainerDetailsAsync(int trainerid, CancellationToken ct)
        {
            var trainer = await _unitOfWork1.GetRepository<Trainer>().GetById(trainerid,ct);
            if (trainer == null)
            {
                return null;
            }
            var model = new TrainerViewModel()
            {
                Id = trainer.Id,
                Name = trainer.Name,
                Email = trainer.Email,
                Phone = trainer.PhoneNumber,
                Specialties = trainer.specialties,
                DateOfBirth = trainer.DateofBirth.ToString(),
                Address = $"{trainer.Address.BuildingNumber} - {trainer.Address.Street} - {trainer.Address.City}",
            };
            var activtrainerShip = await _unitOfWork1.GetRepository<Trainer>().FirstOrDefaultAsync( trainer => trainer.Id == trainerid,ct);

            return model;
        }

        public async Task<TrainerToUpdateViewModel> GetTrainerToUpdateAsync(int trainerid, CancellationToken ct)
        {
            var trainer = await _unitOfWork1.GetRepository<Trainer>().GetById(trainerid, ct);
            if (trainer == null)
            {
                return null;
            }
            var model = new TrainerToUpdateViewModel()
            {
                Name = trainer.Name,
                Email = trainer.Email,
                Phone = trainer.PhoneNumber,
                City = trainer.Address.City,
                Street = trainer.Address.Street,
                BuildingNumber = trainer.Address.BuildingNumber,
                Specialties = trainer.specialties,
            };
            return model;
        }

        //public async Task<bool> UpdateTrainerAsync(int trainerid, MemberToUpdateViewModel model, CancellationToken ct)
        //{
        //   var trainer = _trainerRepository.GetById(trainerid, ct).Result;
        //    if (trainer == null)
        //        return false;
        //    if (trainer.Address == null)
        //        trainer.Address = new Address();
        //    var emailExists = _trainerRepository.AnyAsync(
        //        T => T.Email == model.Email && T.Id != trainerid, ct).Result;
        //    var phoneExists = _trainerRepository.AnyAsync(
        //        T => T.PhoneNumber == model.Phone && T.Id != trainerid, ct).Result;
        //    if (emailExists || phoneExists)
        //    {
        //        return false;
        //    }
        //    trainer.Email = model.Email;
        //    trainer.PhoneNumber = model.Phone;
        //    trainer.Address.BuildingNumber = model.BuildingNumber;
        //    trainer.Address.Street = model.Street;
        //    trainer.Address.City = model.City;
        //    trainer.specialties = model.Specialties;
        //    var count = await _trainerRepository.UpdateAsync(trainer, ct);
        //    return count > 0;
        //}

        public async Task<Resulte> UpdateTrainerAsync(int trainerid, TrainerToUpdateViewModel model, CancellationToken ct)
        {
            var trainer = _unitOfWork1.GetRepository<Trainer>().GetById(trainerid, ct).Result;
            if (trainer == null)
                return Resulte.NoFound("Trainer not found");
            if (trainer.Address == null)
                trainer.Address = new Address();
            var emailExists = _unitOfWork1.GetRepository<Trainer>().AnyAsync(
                T => T.Email == model.Email && T.Id != trainerid, ct).Result;
            var phoneExists = _unitOfWork1.GetRepository<Trainer>().AnyAsync(
                T => T.PhoneNumber == model.Phone && T.Id != trainerid, ct).Result;
            if (emailExists || phoneExists)
            {
                return Resulte.Validation("Email Or PhoneNumber already exists");
            }
            trainer.Email = model.Email;
            trainer.PhoneNumber = model.Phone;
            trainer.Address.BuildingNumber = model.BuildingNumber;
            trainer.Address.Street = model.Street;
            trainer.Address.City = model.City;
            trainer.specialties = model.Specialties;
           _unitOfWork1.GetRepository<Trainer>().Update(trainer);
            var count = await _unitOfWork1.SaveChangesAsync(ct);
            return count > 0 ? Resulte.Ok() : Resulte.Fail("Failed to create trainer");
        }
    }
}
