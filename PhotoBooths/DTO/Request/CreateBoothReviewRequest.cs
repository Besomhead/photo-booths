using System.ComponentModel.DataAnnotations;

namespace PhotoBooths.DTO.Request
{
    public record CreateBoothReviewRequest
    {
        [Required]
        [Range(0, int.MaxValue)]
        public int UserId { get; set; }

        [Required]
        [Range(0, int.MaxValue)]
        public int BoothId { get; set; }

        [Required]
        [Range(0.5, 5)]
        public double Rating { get; set; }

        [Required]
        [MinLength(50)]
        [RegularExpression(@"^[A-z\s]+[A-z\s\.\,]*$", ErrorMessage = "Comment must consist of letters, spaces and/or punctuation marks")]
        public required string Comment { get; set; }
    }
}
