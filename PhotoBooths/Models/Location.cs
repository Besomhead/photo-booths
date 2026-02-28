using System.ComponentModel.DataAnnotations.Schema;

namespace PhotoBooths.Models
{

    [Table("locations")]
    public class Location
    {
        [Column("location_id")]
        public int LocationId { get; set; }
        [Column("name")]
        public required string Name { get; set; }
        [Column("address")]
        public required string Address { get; set; }
        [Column("city")]
        public required string City { get; set; }
        [Column("state")]
        public required string State { get; set; }
        [Column("zip_code")]
        public required string ZipCode { get; set; }

        public List<PhotoBooth> Booths { get; set; } = [];
    }
}
