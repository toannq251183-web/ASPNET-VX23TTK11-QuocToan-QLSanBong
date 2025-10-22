namespace GroundFootball.ViewModels.Ground
{
    public class GroundListViewModel
    {
        public List<GroundCardViewModel> Grounds { get; set; } = new List<GroundCardViewModel>();

        // Filter & Search Parameters
        public DateTime? CheckInDate { get; set; }
        public DateTime? CheckOutDate { get; set; }
        public int Adults { get; set; } = 1;
        public int Children { get; set; } = 0;
        public string? GroundType { get; set; }
        public decimal? MinPrice { get; set; }
        public decimal? MaxPrice { get; set; }
        public string SortBy { get; set; } = "recommended";

        // Pagination
        public int CurrentPage { get; set; } = 1;
        public int TotalPages { get; set; }
        public int PageSize { get; set; } = 6; // Số sân trên mỗi trang
        public int TotalGrounds { get; set; }

        // Data for filter controls
        public List<string> GroundTypes { get; set; } = new List<string>();
        public decimal LowestPrice { get; set; }
        public decimal HighestPrice { get; set; }
    }
}
