namespace PhotoBooths.DTO
{
    public class BoothReviewDto
    {
        public int ReviewId { get; set; }
        public double Rating { get; set; }
        public string Comment { get; set; }
        public DateTime ReviewDate { get; set; }

        public UserDto User { get; set; }

        public PhotoBoothDto Booth { get; set; }

        public BoothReviewDto(int reviewId, double rating, string comment, DateTime reviewDate, UserDto user, PhotoBoothDto booth)
        {
            ReviewId = reviewId;
            Rating = rating;
            Comment = comment;
            ReviewDate = reviewDate;
            User = user;
            Booth = booth;
        }
    }
}
