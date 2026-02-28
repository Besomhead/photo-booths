using System.ComponentModel.DataAnnotations;

namespace PhotoBoothsWeb.Models
{
    public class UpdateBoothReviewRequest
    {
        [Required]
        public int ReviewId { get; set; }

        [Range(0.5, 5, ErrorMessage = "Rating must be between 0.5 and 5")]
        public double? Rating { get; set; }

        [MinLength(50, ErrorMessage = "Comment must be at least 50 characters")]
        [RegularExpression(@"^[A-z\s]+[A-z\s\.\,]*$", ErrorMessage = "Comment must consist of letters, spaces and/or punctuation marks")]
        public string? Comment { get; set; }
    }
}
