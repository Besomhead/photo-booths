namespace PhotoBooths.DTO
{
    public record LocationDto
    {
        public int LocationId { get; set; }
        public string Name { get; set; }
        public string Address { get; set; }
        public string City { get; set; }
        public string State { get; set; }
        public string ZipCode { get; set; }

        public int BoothCount { get; set; }
        public List<PhotoBoothDto> Booths { get; set; } = [];

        public LocationDto(int locationId, string name, string address, string city, string state, string zipCode, List<PhotoBoothDto> booths)
        {
            LocationId = locationId;
            Name = name;
            Address = address;
            City = city;
            State = state;
            ZipCode = zipCode;
            Booths = booths;
            BoothCount = booths.Count;
        }
    }
}