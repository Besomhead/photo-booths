using Microsoft.EntityFrameworkCore;
using PhotoBooths.DTO.Request;
using PhotoBooths.Enum;
using PhotoBooths.Models;
using PhotoBooths.Repository;
using PhotoBooths.Repository.Configuration;

namespace PhotoBooths.Tests.Repository
{
    public class PhotoBoothRepositoryTests : IDisposable
    {
        private readonly RepositoryDbContext _context;
        private readonly AutoMapperConfig _mapperConfig;
        private readonly PhotoBoothRepository _repository;

        public PhotoBoothRepositoryTests()
        {
            var options = new DbContextOptionsBuilder<RepositoryDbContext>()
                .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
                .Options;

            _context = new RepositoryDbContext(options);
            _mapperConfig = new AutoMapperConfig();
            _repository = new PhotoBoothRepository(_context, _mapperConfig);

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
        public void GetAll_ReturnsAllPhotoBooths()
        {
            var booths = _repository.GetAll();

            Assert.Single(booths);
            Assert.Equal(1, booths[0].BoothId);
            Assert.Equal("Test Booth", booths[0].Name);
        }

        [Fact]
        public void GetById_ExistingBooth_ReturnsBoothWithDetails()
        {
            var booth = _repository.GetById(1);

            Assert.NotNull(booth);
            Assert.Equal(1, booth.BoothId);
            Assert.Equal("Test Booth", booth.Name);
            Assert.Equal(PhotoBoothType.OPEN_AIR, booth.Type);
        }

        [Fact]
        public void GetById_NonExistingBooth_ReturnsNull()
        {
            var booth = _repository.GetById(999);

            Assert.Null(booth);
        }

        [Fact]
        public async Task CreateBooth_ValidRequest_CreatesBooth()
        {
            var request = new CreatePhotoBoothRequest
            {
                Name = "New Booth",
                Type = PhotoBoothType.ENCLOSED,
                Description = "New Description",
                HourlyRate = 150.0,
                LocationId = 1
            };

            var result = await _repository.CreateBooth(request);

            Assert.NotNull(result);
            Assert.Equal("New Booth", result.Name);
            Assert.Equal(PhotoBoothType.ENCLOSED, result.Type);
            Assert.Equal(150.0, result.HourlyRate);
        }

        [Fact]
        public async Task UpdateAvailability_ValidRequest_UpdatesAvailability()
        {
            var request = new UpdateBoothAvailabilityRequest
            {
                BoothId = 1,
                AvailabilityStatus = PhotoBoothAvailability.MAINTENANCE
            };

            var result = await _repository.UpdateAvailability(request);

            Assert.NotNull(result);
            Assert.Equal(PhotoBoothAvailability.MAINTENANCE, result.AvailabilityStatus);
        }

        [Fact]
        public async Task DeleteBooth_ExistingBooth_DeletesBooth()
        {
            var result = await _repository.DeleteBooth(1);

            Assert.NotNull(result);
            Assert.Equal(1, result.BoothId);

            var booths = _repository.GetAll();
            Assert.Empty(booths);
        }

        public void Dispose()
        {
            _repository.Dispose();
            _context.Dispose();
        }
    }
}
