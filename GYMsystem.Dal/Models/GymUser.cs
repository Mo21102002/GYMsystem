using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using GYMsystem.Dal.Models.Enums;

namespace GYMsystem.Dal.Models
{
    public class GymUser : BaseEntity
    {
        public string Name { get; set; }
        public string Email { get; set; }
        public string PhoneNumber { get; set; }
        public DateOnly DateofBirth { get; set; }
        public Gender gender { get; set; }
        public Address Address { get; set; }
    }
    public class Address
    {
        public int BuildingNumber { get; set; }
        public string Street { get; set; }
        public string City { get; set; }
        
    }
}
