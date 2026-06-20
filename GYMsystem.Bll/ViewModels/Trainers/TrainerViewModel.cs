using GYMsystem.Dal.Models;
using GYMsystem.Dal.Models.Enums;

namespace GYMsystem.Bll.ViewModels.Trainers
{
    public class TrainerViewModel
    {
        public int Id { get; set; }
        public string Name { get; set; } = default!;
        public string Email { get; set; } = default!;
        public string Phone { get; set; } = default!;
        public Specialties Specialties { get; set; }

        public string DateOfBirth { get; set; } = default!;
        public string Address { get; set; } = default!;


    }
}