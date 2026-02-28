using System.ComponentModel.DataAnnotations;

namespace PhotoBooths.DTO.Request
{
    public record UpdateBoothReviewRequest
    {
        [Required]
        [Range(0, int.MaxValue)]
        public int ReviewId { get; set; }

        [Range(0.5, 5)]
        public double? Rating { get; set; }

        [MinLength(50)]
        [RegularExpression(@"^[A-z\s]+[A-z\s\.\,]*$", ErrorMessage = "Comment must consist of letters, spaces and/or punctuation marks")]
        public string? Comment { get; set; }
    }
}
