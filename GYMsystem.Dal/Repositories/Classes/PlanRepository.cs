using GymManagementSystem.DAL;
using GYMsystem.Dal.Models;
using GYMsystem.Dal.Repositories.Classes;
using GYMsystem.Dal.Repositories.Iterfaces;
using GYMsystem.DbContext;
using GYMsystem.Models;
using Microsoft.EntityFrameworkCore;

namespace GymManagementSystem.DAL.Repositories;

public class PlanRepository : GenericRepository<Plan> ,IPlanRepository
{
    private readonly GYMDbcontext _context;

    public PlanRepository(GYMDbcontext context) : base(context)
    {
        _context = context;
    }

   
}