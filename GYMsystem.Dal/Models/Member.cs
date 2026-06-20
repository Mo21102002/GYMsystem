using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace GYMsystem.Dal.Models
{
    public class Member : GymUser
    {
        public string? Photo { get; set; }

        public HealthRecort HealthRecort { get; set; }
        public ICollection<MemberShip> Plans { get; set; }
        public ICollection<Booking> Sessions { get; set; }

    }
}
