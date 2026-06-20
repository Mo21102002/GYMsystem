 using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using GYMsystem.Dal.Models.Enums;

namespace GYMsystem.Dal.Models
{
    public class Trainer : GymUser
    {
        public Specialties specialties { get; set; }
        public ICollection<Session> sessions { get; set; }
    }
}
