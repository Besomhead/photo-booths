using PhotoBooths.Models;
using System.ComponentModel.DataAnnotations;

namespace PhotoBooths.DTO.Request
{
    public record UpdateLocationRequest
    {
        [Required]
        [Range(0, int.MaxValue)]
        public int LocationId { get; set; }

        [MinLength(3)]
        [RegularExpression(@"^\w+$", ErrorMessage = "Name must consist of digits and/or letters")]
        public string? Name { get; set; }

        [MinLength(10)]
        [RegularExpression(@"^[\w\s]+$", ErrorMessage = "Address must consist of digits, letters and/or spaces")]
        public string? Address { get; set; }

        [MinLength(5)]
        [RegularExpression(@"^[A-z\s]+$", ErrorMessage = "City must consist of letters and/or spaces")]
        public string? City { get; set; }

        [MinLength(2)]
        [RegularExpression(@"^[A-z]+$", ErrorMessage = "State must consist of letters")]
        public string? State { get; set; }

        [MinLength(3), MaxLength(10)]
        [RegularExpression(@"^\d+$", ErrorMessage = "ZipCode must consist of digits")]
        public string? ZipCode { get; set; }

        internal void Update(Location location)
        {
            if (!string.IsNullOrWhiteSpace(Name))
            {
                location.Name = Name;
            }

            if (!string.IsNullOrWhiteSpace(Address))
            {
                location.Address = Address;
            }

            if (!string.IsNullOrWhiteSpace(City))
            {
                location.City = City;
            }

            if (!string.IsNullOrWhiteSpace(State))
            {
                location.State = State;
            }

            if (!string.IsNullOrWhiteSpace(ZipCode))
            {
                location.ZipCode = ZipCode;
            }
        }

        internal bool IsValid()
        {
            return !string.IsNullOrWhiteSpace(Name) ||
                !string.IsNullOrWhiteSpace(Address) ||
                !string.IsNullOrWhiteSpace(City) ||
                !string.IsNullOrWhiteSpace(State) ||
                !string.IsNullOrWhiteSpace(ZipCode);
        }
    }
}
