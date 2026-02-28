using Microsoft.AspNetCore.Mvc;
using Moq;
using PhotoBooths.Controllers;
using PhotoBooths.DTO;
using PhotoBooths.DTO.Request;
using PhotoBooths.Interfaces;

namespace PhotoBooths.Tests.Controllers
{
    public class BoothReviewControllerTests
    {
        private readonly Mock<IBoothReviewRepository> _repositoryMock;
        private readonly BoothReviewController _controller;

        public BoothReviewControllerTests()
        {
            _repositoryMock = new Mock<IBoothReviewRepository>();
            _controller = new BoothReviewController(_repositoryMock.Object);
        }

        private BoothReviewDto CreateTestReview()
        {
            return new BoothReviewDto(
                1,
                5.0,
                "Great booth!",
                DateTime.UtcNow,
                new UserDto(1, "John", "Doe", "john@example.com", "", "1234567890", "123 Test St", new List<string> { "CUSTOMER" }),
                new PhotoBoothDto(1, "Test Booth", PhotoBooths.Enum.PhotoBoothType.OPEN_AIR, "Description", 100.0, PhotoBooths.Enum.PhotoBoothAvailability.AVAILABLE)
            );
        }

        [Fact]
        public void GetAllForBooth_ReturnsOkWithReviews()
        {
            var reviews = new List<BoothReviewDto> { CreateTestReview() };
            _repositoryMock.Setup(r => r.GetAllForBooth(1)).Returns(reviews);

            var result = _controller.GetAllForBooth(1);

            var okResult = Assert.IsType<OkObjectResult>(result);
            var returnedReviews = Assert.IsAssignableFrom<IEnumerable<BoothReviewDto>>(okResult.Value);
            Assert.Single(returnedReviews);
        }

        [Fact]
        public void GetAllWithRating_ReturnsOkWithReviews()
        {
            var reviews = new List<BoothReviewDto> { CreateTestReview() };
            _repositoryMock.Setup(r => r.GetAllWithRating(5.0)).Returns(reviews);

            var result = _controller.GetAllWithRating(5.0);

            var okResult = Assert.IsType<OkObjectResult>(result);
            var returnedReviews = Assert.IsAssignableFrom<IEnumerable<BoothReviewDto>>(okResult.Value);
            Assert.Single(returnedReviews);
        }

        [Fact]
        public async Task CreateReview_ValidRequest_ReturnsOkWithReview()
        {
            var request = new CreateBoothReviewRequest
            {
                UserId = 1,
                BoothId = 1,
                Rating = 5.0,
                Comment = "Excellent service!"
            };
            var createdReview = CreateTestReview();
            _repositoryMock.Setup(r => r.CreateReview(request)).ReturnsAsync(createdReview);

            var result = await _controller.CreateReview(request);

            var okResult = Assert.IsType<OkObjectResult>(result.Result);
            var returnedReview = Assert.IsType<BoothReviewDto>(okResult.Value);
            Assert.Equal(createdReview.ReviewId, returnedReview.ReviewId);
        }

        [Fact]
        public async Task UpdateReview_ValidRequest_ReturnsOkWithUpdatedReview()
        {
            var request = new UpdateBoothReviewRequest
            {
                ReviewId = 1,
                Rating = 4.0,
                Comment = "Updated comment"
            };
            var updatedReview = CreateTestReview();
            _repositoryMock.Setup(r => r.UpdateReview(request)).ReturnsAsync(updatedReview);

            var result = await _controller.UpdateReview(request);

            var okResult = Assert.IsType<OkObjectResult>(result.Result);
            var returnedReview = Assert.IsType<BoothReviewDto>(okResult.Value);
            Assert.Equal(updatedReview.ReviewId, returnedReview.ReviewId);
        }

        [Fact]
        public async Task UpdateReview_NoPropertiesSpecified_ReturnsBadRequest()
        {
            var request = new UpdateBoothReviewRequest { ReviewId = 1 };

            var result = await _controller.UpdateReview(request);

            var badRequestResult = Assert.IsType<BadRequestObjectResult>(result.Result);
            Assert.Equal("At least one request property should be specified", badRequestResult.Value);
        }

        [Fact]
        public async Task DeleteReview_ExistingId_ReturnsOkWithDeletedReview()
        {
            var deletedReview = CreateTestReview();
            _repositoryMock.Setup(r => r.DeleteReview(1)).ReturnsAsync(deletedReview);

            var result = await _controller.DeleteReview(1);

            var okResult = Assert.IsType<OkObjectResult>(result.Result);
            var returnedReview = Assert.IsType<BoothReviewDto>(okResult.Value);
            Assert.Equal(deletedReview.ReviewId, returnedReview.ReviewId);
        }
    }
}
