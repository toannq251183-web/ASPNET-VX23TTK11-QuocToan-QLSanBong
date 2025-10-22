using GroundFootball.Data;
using GroundFootball.Services.Interfaces;
using GroundFootball.ViewModels.Ground;
using Microsoft.EntityFrameworkCore;

namespace GroundFootball.Services.Implementations
{
    public class GroundService : IGroundService
    {
        private readonly ApplicationDbContext _context;
        private readonly ILogger<GroundService> _logger;

        public GroundService(ApplicationDbContext context, ILogger<GroundService> logger)
        {
            _context = context;
            _logger = logger;
        }

        public async Task<GroundListViewModel> GetFilteredGroundsAsync(GroundListViewModel searchModel)
        {
            var query = _context.Grounds.Include(r => r.Reviews).AsQueryable();

            // Filtering logic (as implemented before)
            int totalGuests = searchModel.Adults + searchModel.Children;
            if (!string.IsNullOrEmpty(searchModel.GroundType)) query = query.Where(r => r.GroundType == searchModel.GroundType);

            var allMatchingGrounds = await query.ToListAsync();
            var totalGrounds = allMatchingGrounds.Count;

            var GroundsForPage = allMatchingGrounds
                .Skip((searchModel.CurrentPage - 1) * searchModel.PageSize)
                .Take(searchModel.PageSize)
                .Select(Ground => new GroundCardViewModel
                {
                    Id = Ground.Id,
                    Name = Ground.Name,
                    Description = Ground.Description,
                    ImageUrl = Ground.ImageUrl,
                    GroundType = Ground.GroundType,
                    AverageRating = Ground.AverageRating,
                    ReviewsCount = Ground.Reviews?.Count ?? 0,
                }).ToList();

            var viewModel = new GroundListViewModel
            {
                Grounds = GroundsForPage,
                CurrentPage = searchModel.CurrentPage,
                TotalGrounds = totalGrounds,
                PageSize = searchModel.PageSize,
                TotalPages = (int)Math.Ceiling(totalGrounds / (double)searchModel.PageSize),
                GroundTypes = await _context.Grounds.Select(r => r.GroundType).Distinct().ToListAsync(),
            };

            // Copy search parameters back to the model
            viewModel.CheckInDate = searchModel.CheckInDate;
            viewModel.CheckOutDate = searchModel.CheckOutDate;
            viewModel.Adults = searchModel.Adults;
            viewModel.Children = searchModel.Children;
            viewModel.GroundType = searchModel.GroundType;
            viewModel.MinPrice = searchModel.MinPrice ?? viewModel.LowestPrice;
            viewModel.MaxPrice = searchModel.MaxPrice ?? viewModel.HighestPrice;
            viewModel.SortBy = searchModel.SortBy;

            return viewModel;
        }

        public async Task<GroundDetailsViewModel> GetGroundDetailsAsync(int GroundId)
        {
            var Ground = await _context.Grounds
                .Include(r => r.Reviews)
                .AsNoTracking()
                .FirstOrDefaultAsync(r => r.Id == GroundId);

            if (Ground == null)
            {
                // Instead of returning null, throw an exception or handle as needed.
                // Here, we throw an exception to match the non-nullable return type.
                throw new InvalidOperationException($"Ground with ID {GroundId} not found.");
            }

            var similarGrounds = await _context.Grounds
                .Where(r => r.GroundType == Ground.GroundType && r.Id != GroundId)
                .Take(4)
                .Select(r => new SimilarGroundViewModel
                {
                    Id = r.Id,
                    Name = r.Name,
                    ImageUrl = r.ImageUrl,
                    Price = r.Price,
                    Rating = r.AverageRating
                })
                .ToListAsync();

            var viewModel = new GroundDetailsViewModel
            {
                Id = Ground.Id,
                Name = Ground.Name,
                Description = Ground.Description,
                MainImageUrl = Ground.ImageUrl,
                ImageUrls = new List<string> { Ground.ImageUrl },
                GroundType = Ground.GroundType,
                Price = Ground.Price,
                AverageRating = Ground.AverageRating,
                ReviewsCount = Ground.Reviews.Count,
                Reviews = Ground.Reviews.Select(rev => new ReviewViewModel
                {
                    UserName = "Anonymous",
                    Rating = rev.Rating,
                    Comment = rev.Comment,
                    Date = rev.CreatedDate
                }).ToList(),
                Features = new List<GroundFeatureViewModel>
        {
            new() { Name = "Khăn lạnh miễn phí", Icon = "" },
            new() { Name = "Nước đá miễn phí", Icon = "" },
        },
                SimilarGrounds = similarGrounds
            };

            return viewModel;
        }

        public async Task<List<GroundCardViewModel>> GetFeaturedGroundsAsync(int count)
        {
            return await _context.Grounds
                .OrderByDescending(r => r.AverageRating)
                .Take(count)
                .Select(r => new GroundCardViewModel
                {
                    Id = r.Id,
                    Name = r.Name,
                    Description = r.Description,
                    ImageUrl = r.ImageUrl,
                    GroundType = r.GroundType,
                    Price = r.Price,
                    AverageRating = r.AverageRating
                })
                .ToListAsync();
        }
    }
}
