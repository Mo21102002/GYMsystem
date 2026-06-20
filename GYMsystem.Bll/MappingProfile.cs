using AutoMapper;
using GymManagementSystem.BLL.ViewModels.MemberViewModels;
using GYMsystem.Bll.ViewModels.Session;
using GYMsystem.Dal.Models;

namespace GYMsystem.Bll
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            CreateMap<CreateMemberViewModel, Member>()
                .ForMember(d => d.PhoneNumber,
                    o => o.MapFrom(s => s.Phone))

                .ForMember(d => d.DateofBirth,
                    o => o.MapFrom(s => s.DateOfBirth))

                .ForMember(d => d.gender,
                    o => o.MapFrom(s => s.Gender))

                .ForMember(d => d.Address,
                    o => o.MapFrom(s => new Address
                    {
                        Street = s.Street,
                        City = s.City,
                        BuildingNumber = s.BuildingNumber
                    }))

                .ForMember(d => d.HealthRecort,
                    o => o.MapFrom(s => new HealthRecort
                    {
                        BloodType = s.HealthRecordViewModel.BloodType,
                        Height = s.HealthRecordViewModel.Height,
                        Weight = s.HealthRecordViewModel.Weight,
                        note = s.HealthRecordViewModel.Note
                    }));


            CreateMap<Member, MemberViewModel>()
                .ForMember(d => d.DateOfBirth,
                    o => o.MapFrom(s => s.DateofBirth.ToShortDateString()))
                .ForMember(d => d.Address,
                    o => o.MapFrom(s =>
                        $"{s.Address.BuildingNumber} - {s.Address.Street} - {s.Address.City}"));


            CreateMap<HealthRecort, HealthRecordViewModel>();


            CreateMap<Member, MemberToUpdateViewModel>()
                .ForMember(d => d.City,
                    o => o.MapFrom(s => s.Address.City))
                .ForMember(d => d.BuildingNumber,
                    o => o.MapFrom(s => s.Address.BuildingNumber))
                .ForMember(d => d.Street,
                    o => o.MapFrom(s => s.Address.Street));

            MapSession();



        }
         
        private void MapSession()
        {
            CreateMap<CreateSessionViewModel, Session>();
            CreateMap<Trainer, TrainerViewModels>();
            CreateMap<Category, CategoryViewModel>();
            CreateMap<Session, SessionViewModel>()
            .ForMember(D => D.TrainerName, o => o.MapFrom(s => s.Trainer.Name))
            .ForMember(D => D.CategoryName, o => o.MapFrom(s => s.Category.CategoryName));
            CreateMap<Session, SessionToUpdateViewModel>();
        }
    }
}