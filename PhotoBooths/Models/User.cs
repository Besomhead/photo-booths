using System.ComponentModel.DataAnnotations.Schema;

namespace PhotoBooths.Models
{
    [Table("users")]
    public class User
    {
        [Column("user_id")]
        public int UserId { get; set; }
        [Column("first_name")]
        public required string FirstName { get; set; }
        [Column("last_name")]
        public required string LastName { get; set; }
        [Column("email")]
        public required string Email { get; set; }
        [Column("password")]
        public required string Password { get; set; }
        [Column("phone_number")]
        public required string PhoneNumber { get; set; }
        [Column("address")]
        public required string Address { get; set; }
        [Column("roles")]
        public List<Enum.RoleName> Roles { get; set; } = [];
        [Column("review_id")]
        public List<BoothReview> Reviews { get; set; } = [];
        [Column("booking_id")]
        public List<Booking> Bookings { get; set; } = [];

        [Column("created_at")]
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        [Column("updated_at")]
        public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

        [Column("is_active")]
        public bool IsActive { get; set; } = true;
    }
}
