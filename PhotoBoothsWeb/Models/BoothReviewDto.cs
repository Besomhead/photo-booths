namespace PhotoBoothsWeb.Models
{
    public class BoothReviewDto
    {
        public int ReviewId { get; set; }
        public double Rating { get; set; }
        public string Comment { get; set; } = string.Empty;
        public DateTime ReviewDate { get; set; }
        public UserDto? User { get; set; }
        public PhotoBoothDto? Booth { get; set; }
    }
}
