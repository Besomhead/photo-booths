using System.ComponentModel.DataAnnotations;

namespace PhotoBooths.DTO.Request
{
    public record CreateLocationRequest
    {
        [Required]
        [MinLength(3)]
        [RegularExpression(@"^\w+$", ErrorMessage = "Name must consist of digits and/or letters")]
        public required string Name { get; set; }

        [Required]
        [MinLength(10)]
        [RegularExpression(@"^[\w\s]+$", ErrorMessage = "Address must consist of digits, letters and/or spaces")]
        public required string Address { get; set; }

        [Required]
        [MinLength(5)]
        [RegularExpression(@"^[A-z\s]+$", ErrorMessage = "City must consist of letters and/or spaces")]
        public required string City { get; set; }

        [Required]
        [MinLength(2)]
        [RegularExpression(@"^[A-z]+$", ErrorMessage = "State must consist of letters")]
        public required string State { get; set; }

        [Required]
        [MinLength(3), MaxLength(10)]
        [RegularExpression(@"^\d+$", ErrorMessage = "ZipCode must consist of digits")]
        public required string ZipCode { get; set; }
    }
}
