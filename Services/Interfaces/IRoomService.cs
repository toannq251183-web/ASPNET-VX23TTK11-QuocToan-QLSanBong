using GroundFootball.ViewModels.Ground;

namespace GroundFootball.Services.Interfaces
{
    public interface IGroundService
    {
        Task<GroundListViewModel> GetFilteredGroundsAsync(GroundListViewModel searchModel);
        Task<GroundDetailsViewModel> GetGroundDetailsAsync(int GroundId);
        Task<List<GroundCardViewModel>> GetFeaturedGroundsAsync(int count);
    }
}
