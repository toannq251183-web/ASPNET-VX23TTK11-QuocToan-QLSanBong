using GroundFootball.Data;
using GroundFootball.Services.Interfaces;
using GroundFootball.ViewModels.Ground;
using GroundFootball.ViewModels.GroundsViewModel;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace GroundFootball.Controllers
{
    public class GroundsController : Controller
    {
        private readonly IGroundService _GroundService;

        public GroundsController(IGroundService GroundService)
        {
            _GroundService = GroundService;
        }

        public async Task<IActionResult> Index([FromQuery] GroundListViewModel searchModel)
        {
            // Set default values if not provided
            searchModel.CurrentPage = searchModel.CurrentPage > 0 ? searchModel.CurrentPage : 1;
            searchModel.PageSize = searchModel.PageSize > 0 ? searchModel.PageSize : 9;
            searchModel.Adults = searchModel.Adults > 0 ? searchModel.Adults : 1;

            var viewModel = await _GroundService.GetFilteredGroundsAsync(searchModel);
            return View(viewModel);
        }

        public async Task<IActionResult> Details(int id)
        {
            try
            {
                var GroundDetails = await _GroundService.GetGroundDetailsAsync(id);
                return View(GroundDetails);
            }
            catch (InvalidOperationException)
            {
                return NotFound();
            }
        }
    }
}
