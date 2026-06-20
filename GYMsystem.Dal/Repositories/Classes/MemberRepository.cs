using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using GYMsystem.Dal.Models;
using GYMsystem.Dal.Repositories.Iterfaces;
using GYMsystem.DbContext;
using Microsoft.EntityFrameworkCore;

namespace GYMsystem.Dal.Repositories.Classes
{
    public class MemberRepository : GenericRepository<Member>,IMemberRepository 
    {
        private readonly GYMDbcontext _context;

        public MemberRepository(GYMDbcontext context) : base(context)
        {
            _context = context;
        }

        
    }
}
