using GYMsystem.Bll.ViewModels.Home;

public interface IHomeService

{

    Task<HomeViewModel> GetDashboardDataAsync(CancellationToken ct);

}