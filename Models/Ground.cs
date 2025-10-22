namespace GroundFootball.Models
{
    public class Ground
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public decimal Price { get; set; }
        public string ImageUrl { get; set; }
        public string GroundType { get; set; }
        public bool IsAvailable { get; set; } = true;
        public double AverageRating { get; set; } = 0;

        public virtual ICollection<Booking> Bookings { get; set; }
        public virtual ICollection<Review> Reviews { get; set; }
    }
}
