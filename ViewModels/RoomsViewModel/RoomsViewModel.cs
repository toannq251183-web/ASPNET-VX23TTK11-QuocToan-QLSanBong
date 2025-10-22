namespace GroundFootball.ViewModels.GroundsViewModel
{
    public class GroundsViewModel
    {
        public List<GroundDisplayViewModel> Grounds { get; set; } = new List<GroundDisplayViewModel>();
        public int TotalGrounds { get; set; }
        public int CurrentPage { get; set; } = 1;
        public int TotalPages { get; set; } = 1;
        public DateTime CheckIn { get; set; } = DateTime.Today;
        public DateTime CheckOut { get; set; } = DateTime.Today.AddDays(1);
        public int Adults { get; set; } = 2;
        public int Children { get; set; } = 0;
    }

    public class GroundDisplayViewModel
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public string ImageUrl { get; set; }
        public string GroundType { get; set; }
        public string BedType { get; set; }
        public int Size { get; set; }
        public int Capacity { get; set; }
        public decimal Price { get; set; }
        public decimal OriginalPrice { get; set; }
        public bool IsPromotion { get; set; }
        public double AverageRating { get; set; }
        public int ReviewsCount { get; set; }
        public bool IsFavorited { get; set; }
        public bool IncludeBreakfast { get; set; }
        public List<GroundFeature> Features { get; set; } = new List<GroundFeature>();
    }

    public class GroundFeature
    {
        public string Name { get; set; }
        public string Icon { get; set; }
    }
}
