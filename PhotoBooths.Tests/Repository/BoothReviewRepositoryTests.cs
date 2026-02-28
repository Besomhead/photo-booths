using Microsoft.EntityFrameworkCore;
using PhotoBooths.DTO.Request;
using PhotoBooths.Enum;
using PhotoBooths.Models;
using PhotoBooths.Repository;
using PhotoBooths.Repository.Configuration;

namespace PhotoBooths.Tests.Repository
{
    public class BoothReviewRepositoryTests : IDisposable
    {
        private readonly RepositoryDbContext _context;
        private readonly AutoMapperConfig _mapperConfig;
        private readonly BoothReviewRepository _repository;

        public BoothReviewRepositoryTests()
        {
            var options = new DbContextOptionsBuilder<RepositoryDbContext>()
                .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
                .Options;

            _context = new RepositoryDbContext(options);
            _mapperConfig = new AutoMapperConfig();
            _repository = new BoothReviewRepository(_context, _mapperConfig);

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

            var review = new BoothReview
            {
                ReviewId = 1,
                User = user,
                Booth = booth,
                Rating = 5.0,
                Comment = "Great booth!",
                ReviewDate = DateTime.UtcNow
            };

            _context.Users.Add(user);
            _context.Locations.Add(location);
            _context.PhotoBooths.Add(booth);
            _context.Reviews.Add(review);
            _context.SaveChanges();
        }

        [Fact]
        public void GetAllForBooth_ReturnsReviewsForSpecificBooth()
        {
            var reviews = _repository.GetAllForBooth(1);

            Assert.Single(reviews);
            Assert.Equal(1, reviews[0].ReviewId);
            Assert.Equal(5.0, reviews[0].Rating);
        }

        [Fact]
        public void GetAllForBooth_NoReviews_ReturnsEmptyList()
        {
            var reviews = _repository.GetAllForBooth(999);

            Assert.Empty(reviews);
        }

        [Fact]
        public void GetAllWithRating_ReturnsReviewsWithMinimumRating()
        {
            var reviews = _repository.GetAllWithRating(4.0);

            Assert.Single(reviews);
            Assert.True(reviews[0].Rating >= 4.0);
        }

        [Fact]
        public void GetAllWithRating_HighRating_ReturnsEmptyList()
        {
            var reviews = _repository.GetAllWithRating(5.5);

            Assert.Empty(reviews);
        }

        [Fact]
        public async Task CreateReview_ValidRequest_CreatesReview()
        {
            var request = new CreateBoothReviewRequest
            {
                UserId = 1,
                BoothId = 1,
                Rating = 4.5,
                Comment = "Good experience"
            };

            var result = await _repository.CreateReview(request);

            Assert.NotNull(result);
            Assert.Equal(4.5, result.Rating);
            Assert.Equal("Good experience", result.Comment);
        }

        [Fact]
        public async Task UpdateReview_ValidRequest_UpdatesReview()
        {
            var request = new UpdateBoothReviewRequest
            {
                ReviewId = 1,
                Rating = 4.0,
                Comment = "Updated comment"
            };

            var result = await _repository.UpdateReview(request);

            Assert.NotNull(result);
            Assert.Equal(4.0, result.Rating);
            Assert.Equal("Updated comment", result.Comment);
        }

        [Fact]
        public async Task UpdateReview_OnlyRating_UpdatesOnlyRating()
        {
            var request = new UpdateBoothReviewRequest
            {
                ReviewId = 1,
                Rating = 3.5
            };

            var result = await _repository.UpdateReview(request);

            Assert.NotNull(result);
            Assert.Equal(3.5, result.Rating);
            Assert.Equal("Great booth!", result.Comment);
        }

        [Fact]
        public async Task UpdateReview_OnlyComment_UpdatesOnlyComment()
        {
            var request = new UpdateBoothReviewRequest
            {
                ReviewId = 1,
                Comment = "New comment only"
            };

            var result = await _repository.UpdateReview(request);

            Assert.NotNull(result);
            Assert.Equal(5.0, result.Rating);
            Assert.Equal("New comment only", result.Comment);
        }

        [Fact]
        public async Task DeleteReview_ExistingReview_DeletesReview()
        {
            var result = await _repository.DeleteReview(1);

            Assert.NotNull(result);
            Assert.Equal(1, result.ReviewId);

            var reviews = _repository.GetAllForBooth(1);
            Assert.Empty(reviews);
        }

        public void Dispose()
        {
            _repository.Dispose();
            _context.Dispose();
        }
    }
}
