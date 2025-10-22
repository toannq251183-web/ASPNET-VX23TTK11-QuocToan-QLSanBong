namespace GroundFootball.ViewModels.Admin
{
    public class GroundsViewModel
    {
        public List<GroundItemViewModel> Grounds { get; set; } = new List<GroundItemViewModel>();
        public string SearchTerm { get; set; }
        public string GroundType { get; set; }
        public string Status { get; set; }
        public string SortBy { get; set; }
        public int TotalGrounds { get; set; }
        public int Page { get; set; } = 1;
        public int PageSize { get; set; } = 10;
        public int TotalPages => (int)Math.Ceiling(TotalGrounds / (double)PageSize);

        // Ground counts by status
        public int AvailableCount { get; set; }
        public int OccupiedCount { get; set; }
        public int MaintenanceCount { get; set; }
        public int CleaningCount { get; set; }
    }

    public class GroundItemViewModel
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string GroundType { get; set; }
        public decimal Price { get; set; }
        public int Capacity { get; set; }
        public string Status { get; set; }
        public int Floor { get; set; }
        public string GroundNumber { get; set; }
        public double Rating { get; set; }
        public string ImageUrl { get; set; }
        public string Description { get; set; }
        public List<string> Amenities { get; set; } = new List<string>();
    }
}
