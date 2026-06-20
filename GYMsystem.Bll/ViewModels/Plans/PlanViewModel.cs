using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GYMsystem.Bll.ViewModels.Plans
{
    public class PlanViewModel
    {
        public int Id { get; set; } = default;
        public string Name { get; set; } = default!;
        public string Description { get; set; } = default!;
        public int DurationDays { get; set; } = default;
        public decimal Price { get; set; }= default;
        public bool IsActive { get; set; } = default;
    }
}
