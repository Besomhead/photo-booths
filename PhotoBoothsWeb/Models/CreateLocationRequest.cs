using System.ComponentModel.DataAnnotations;

namespace PhotoBoothsWeb.Models
{
    public class CreateLocationRequest
    {
        [Required(ErrorMessage = "Name is required")]
        [MinLength(3, ErrorMessage = "Name must be at least 3 characters")]
        [RegularExpression(@"^\w+$", ErrorMessage = "Name must consist of digits and/or letters")]
        public string Name { get; set; } = string.Empty;

        [Required(ErrorMessage = "Address is required")]
        [MinLength(10, ErrorMessage = "Address must be at least 10 characters")]
        [RegularExpression(@"^[\w\s]+$", ErrorMessage = "Address must consist of digits, letters and/or spaces")]
        public string Address { get; set; } = string.Empty;

        [Required(ErrorMessage = "City is required")]
        [MinLength(5, ErrorMessage = "City must be at least 5 characters")]
        [RegularExpression(@"^[A-z\s]+$", ErrorMessage = "City must consist of letters and/or spaces")]
        public string City { get; set; } = string.Empty;

        [Required(ErrorMessage = "State is required")]
        [MinLength(2, ErrorMessage = "State must be at least 2 characters")]
        [RegularExpression(@"^[A-z]+$", ErrorMessage = "State must consist of letters")]
        public string State { get; set; } = string.Empty;

        [Required(ErrorMessage = "Zip code is required")]
        [MinLength(3, ErrorMessage = "Zip code must be at least 3 characters")]
        [MaxLength(10, ErrorMessage = "Zip code must not exceed 10 characters")]
        [RegularExpression(@"^\d+$", ErrorMessage = "Zip code must consist of digits")]
        public string ZipCode { get; set; } = string.Empty;
    }
}
