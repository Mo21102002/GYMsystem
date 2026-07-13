using System.Diagnostics;
using GYMsystem.Models;
using Microsoft.AspNetCore.Mvc;
using GYMsystem.Bll.Services.Interfaces;
using GYMsystem.Bll.ViewModels.Home;
using Microsoft.AspNetCore.Authorization;

namespace GYMsystem.Controllers
{
    [Authorize]
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;
        private readonly IHomeService _homeService;

        public HomeController(
            ILogger<HomeController> logger,
            IHomeService homeService)
        {
            _logger = logger;
            _homeService = homeService;
        }

        public async Task<IActionResult> Index(CancellationToken ct)
        {
            var model = await _homeService.GetDashboardDataAsync(ct);
            return View(model);
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel
            {
                RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier
            });
        }
    }
}