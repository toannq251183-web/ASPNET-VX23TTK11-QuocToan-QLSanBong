namespace GroundFootball.ViewModels.Ground
{
    public class GroundCardViewModel
    {
        public int Id { get; set; }
        public required string Name { get; set; }
        public string? Description { get; set; }
        public required string ImageUrl { get; set; }
        public required string GroundType { get; set; }
        public int Capacity { get; set; }
        public decimal Price { get; set; }
        public double AverageRating { get; set; }
        public int ReviewsCount { get; set; }
        public List<string> Amenities { get; set; } = new List<string>();
    }
}
