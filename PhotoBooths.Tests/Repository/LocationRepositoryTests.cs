using Microsoft.EntityFrameworkCore;
using PhotoBooths.DTO.Request;
using PhotoBooths.Enum;
using PhotoBooths.Models;
using PhotoBooths.Repository;
using PhotoBooths.Repository.Configuration;

namespace PhotoBooths.Tests.Repository
{
    public class LocationRepositoryTests : IDisposable
    {
        private readonly RepositoryDbContext _context;
        private readonly AutoMapperConfig _mapperConfig;
        private readonly LocationRepository _repository;

        public LocationRepositoryTests()
        {
            var options = new DbContextOptionsBuilder<RepositoryDbContext>()
                .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
                .Options;

            _context = new RepositoryDbContext(options);
            _mapperConfig = new AutoMapperConfig();
            _repository = new LocationRepository(_context, _mapperConfig);

            SeedDatabase();
        }

        private void SeedDatabase()
        {
            var location = new Location
            {
                LocationId = 1,
                Name = "Test Location",
                Address = "123 Test St",
                City = "Test City",
                State = "TS",
                ZipCode = "12345"
            };

            var booth = new PhotoBooth
            {
                BoothId = 1,
                Name = "Test Booth",
                Type = PhotoBoothType.OPEN_AIR,
                Description = "Test Description",
                HourlyRate = 100.0,
                AvailabilityStatus = PhotoBoothAvailability.AVAILABLE,
                Location = location
            };

            _context.Locations.Add(location);
            _context.PhotoBooths.Add(booth);
            _context.SaveChanges();
        }

        [Fact]
        public void GetList_ReturnsAllLocationsWithBoothCount()
        {
            var locations = _repository.GetList();

            Assert.Single(locations);
            Assert.Equal(1, locations[0].LocationId);
            Assert.Equal("Test Location", locations[0].Name);
            Assert.Equal(1, locations[0].BoothCount);
        }

        [Fact]
        public void GetLocationById_ExistingLocation_ReturnsLocationWithBooths()
        {
            var location = _repository.GetLocationById(1);

            Assert.NotNull(location);
            Assert.Equal(1, location.LocationId);
            Assert.Equal("Test Location", location.Name);
            Assert.Single(location.Booths);
        }

        [Fact]
        public void GetLocationById_NonExistingLocation_ReturnsNull()
        {
            var location = _repository.GetLocationById(999);

            Assert.Null(location);
        }

        [Fact]
        public async Task CreateLocation_ValidRequest_CreatesLocation()
        {
            var request = new CreateLocationRequest
            {
                Name = "New Location",
                Address = "456 New St",
                City = "New City",
                State = "NS",
                ZipCode = "54321"
            };

            var result = await _repository.CreateLocation(request);

            Assert.NotNull(result);
            Assert.Equal("New Location", result.Name);
            Assert.Equal("456 New St", result.Address);
        }

        [Fact]
        public async Task UpdateLocation_ValidRequest_UpdatesLocation()
        {
            var request = new UpdateLocationRequest
            {
                LocationId = 1,
                Name = "Updated Location"
            };

            var result = await _repository.UpdateLocation(request);

            Assert.NotNull(result);
            Assert.Equal("Updated Location", result.Name);
        }

        [Fact]
        public async Task DeleteLocation_ExistingLocation_DeletesLocation()
        {
            var result = await _repository.DeleteLocation(1);

            Assert.NotNull(result);
            Assert.Equal(1, result.LocationId);

            var locations = _repository.GetList();
            Assert.Empty(locations);
        }

        public void Dispose()
        {
            _repository.Dispose();
            _context.Dispose();
        }
    }
}
