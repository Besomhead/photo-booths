using Microsoft.EntityFrameworkCore;
using PhotoBooths.DTO.Request;
using PhotoBooths.Enum;
using PhotoBooths.Models;
using PhotoBooths.Repository;
using PhotoBooths.Repository.Configuration;

namespace PhotoBooths.Tests.Repository
{
    public class BookingRepositoryTests : IDisposable
    {
        private readonly RepositoryDbContext _context;
        private readonly AutoMapperConfig _mapperConfig;
        private readonly BookingRepository _repository;

        public BookingRepositoryTests()
        {
            var options = new DbContextOptionsBuilder<RepositoryDbContext>()
                .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
                .Options;

            _context = new RepositoryDbContext(options);
            _mapperConfig = new AutoMapperConfig();
            _repository = new BookingRepository(_context, _mapperConfig);

            SeedDatabase();
        }

        private void SeedDatabase()
        {
            var user = new User
            {
                UserId = 1,
                FirstName = "John",
                LastName = "Doe",
                Email = "john@example.com",
                Password = "hashedpassword",
                PhoneNumber = "1234567890",
                Address = "123 Test St",
                Roles = [RoleName.CUSTOMER],
                IsActive = true
            };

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

            var booking = new Booking
            {
                BookingId = 1,
                User = user,
                Booth = booth,
                StartDateTime = DateTime.UtcNow,
                EndDateTime = DateTime.UtcNow.AddHours(2),
                TotalCost = 200.0,
                Status = BookingStatus.PENDING
            };

            _context.Users.Add(user);
            _context.Locations.Add(location);
            _context.PhotoBooths.Add(booth);
            _context.Bookings.Add(booking);
            _context.SaveChanges();
        }

        [Fact]
        public void GetAllForBooth_ReturnsBookingsForSpecificBooth()
        {
            var bookings = _repository.GetAllForBooth(1);

            Assert.Single(bookings);
            Assert.Equal(1, bookings[0].BookingId);
        }

        [Fact]
        public void GetAllForBooth_NoBookings_ReturnsEmptyList()
        {
            var bookings = _repository.GetAllForBooth(999);

            Assert.Empty(bookings);
        }

        [Fact]
        public void GetAllForUser_ReturnsBookingsForSpecificUser()
        {
            var bookings = _repository.GetAllForUser(1);

            Assert.Single(bookings);
            Assert.Equal(1, bookings[0].BookingId);
        }

        [Fact]
        public void GetAllForUser_NoBookings_ReturnsEmptyList()
        {
            var bookings = _repository.GetAllForUser(999);

            Assert.Empty(bookings);
        }

        [Fact]
        public async Task Create_ValidRequest_CreatesBooking()
        {
            var request = new CreateBookingRequest
            {
                UserId = 1,
                BoothId = 1,
                StartDateTime = DateTime.UtcNow.AddDays(1),
                EndDateTime = DateTime.UtcNow.AddDays(1).AddHours(3),
                TotalCost = 300.0
            };

            var result = await _repository.Create(request);

            Assert.NotNull(result);
            Assert.Equal(300.0, result.TotalCost);
            Assert.Equal(BookingStatus.PENDING, result.Status);
        }

        [Fact]
        public async Task Delete_ExistingBooking_DeletesBooking()
        {
            var result = await _repository.Delete(1);

            Assert.NotNull(result);
            Assert.Equal(1, result.BookingId);

            var bookings = _repository.GetAllForBooth(1);
            Assert.Empty(bookings);
        }

        [Fact]
        public async Task UpdateStatus_ValidRequest_UpdatesBookingStatus()
        {
            var request = new UpdateBookingStatusRequest
            {
                BookingId = 1,
                BookingStatus = BookingStatus.CONFIRMED
            };

            var result = await _repository.UpdateStatus(request);

            Assert.NotNull(result);
            Assert.Equal(BookingStatus.CONFIRMED, result.Status);
        }

        public void Dispose()
        {
            _repository.Dispose();
            _context.Dispose();
        }
    }
}
