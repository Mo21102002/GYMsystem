using GYMsystem.Bll.ViewModels.Home;
using GYMsystem.Dal.Models;
using GYMsystem.Dal;

public class HomeService : IHomeService
{
    private readonly IUnitOfWork _unitOfWork;

    public HomeService(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<HomeViewModel> GetDashboardDataAsync(CancellationToken ct)
    {
        var members = await _unitOfWork
            .GetRepository<Member>()
            .GetAll(ct: ct);

        var trainers = await _unitOfWork
            .GetRepository<Trainer>()
            .GetAll(ct: ct);

        var sessions = await _unitOfWork
            .GetRepository<Session>()
            .GetAll(ct: ct);

        var memberships = await _unitOfWork
            .GetRepository<MemberShip>()
            .GetAll(ct: ct);

        return new HomeViewModel
        {
            TotalMembers = members.Count(),

            ActiveMembers = memberships
                .Where(m => m.IsActive)
                .Select(m => m.MemberId)
                .Distinct()
                .Count(),

            TotalTrainers = trainers.Count(),

            UpcomingSessions = sessions.Count(s =>
                s.StartDate > DateTime.UtcNow),

            OngoingSessions = sessions.Count(s =>
                s.StartDate <= DateTime.UtcNow &&
                s.EndDate >= DateTime.UtcNow),

            CompletedSessions = sessions.Count(s =>
                s.EndDate < DateTime.UtcNow)
        };
    }
}