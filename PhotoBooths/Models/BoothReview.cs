using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace PhotoBooths.Models
{

    [Table("booth_reviews")]
    public class BoothReview
    {
        [Key]
        [Column("review_id")]
        public int ReviewId { get; set; }
        [Column("rating")]
        public double Rating { get; set; }
        [Column("comment")]
        public required string Comment { get; set; }
        [Column("review_date")]
        public DateTime ReviewDate { get; set; }

        public required User User { get; set; }

        public required PhotoBooth Booth { get; set; }
    }
}
