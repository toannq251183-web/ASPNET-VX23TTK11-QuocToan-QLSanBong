using GroundFootball.Data;
using GroundFootball.Models;
using GroundFootball.Services.Interfaces;
using GroundFootball.ViewModels.Ground;
using GroundFootball.ViewModels.GroundsViewModel;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Diagnostics;

namespace GroundFootball.Controllers
{
    public class HomeController : Controller
    {
        private readonly IGroundService _GroundService;

        public HomeController(IGroundService GroundService)
        {
            _GroundService = GroundService;
        }

        public async Task<IActionResult> Index()
        {
            var featuredGrounds = await _GroundService.GetFeaturedGroundsAsync(4);
            return View(featuredGrounds);
        }

        public async Task<IActionResult> Grounds(GroundListViewModel searchModel)
        {
            // The controller just calls the service. All logic is in the service.
            var viewModel = await _GroundService.GetFilteredGroundsAsync(searchModel);
            return View(viewModel);
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
