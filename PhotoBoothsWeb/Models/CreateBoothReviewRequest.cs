using System.ComponentModel.DataAnnotations;

namespace PhotoBoothsWeb.Models
{
    public class CreateBoothReviewRequest
    {
        [Required]
        public int UserId { get; set; }

        [Required(ErrorMessage = "Please select a photo booth")]
        [Range(1, int.MaxValue, ErrorMessage = "Please select a photo booth")]
        public int BoothId { get; set; }

        [Required(ErrorMessage = "Rating is required")]
        [Range(0.5, 5, ErrorMessage = "Rating must be between 0.5 and 5")]
        public double Rating { get; set; }

        [Required(ErrorMessage = "Comment is required")]
        [MinLength(50, ErrorMessage = "Comment must be at least 50 characters")]
        [RegularExpression(@"^[A-z\s]+[A-z\s\.\,]*$", ErrorMessage = "Comment must consist of letters, spaces and/or punctuation marks")]
        public string Comment { get; set; } = string.Empty;
    }
}
