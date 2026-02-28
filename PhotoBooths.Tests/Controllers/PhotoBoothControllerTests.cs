using Microsoft.AspNetCore.Mvc;
using Moq;
using PhotoBooths.Controllers;
using PhotoBooths.DTO;
using PhotoBooths.DTO.Request;
using PhotoBooths.Interfaces;

namespace PhotoBooths.Tests.Controllers
{
    public class PhotoBoothControllerTests
    {
        private readonly Mock<IPhotoBoothRepository> _repositoryMock;
        private readonly PhotoBoothController _controller;

        public PhotoBoothControllerTests()
        {
            _repositoryMock = new Mock<IPhotoBoothRepository>();
            _controller = new PhotoBoothController(_repositoryMock.Object);
        }

        private PhotoBoothDto CreateTestPhotoBooth()
        {
            return new PhotoBoothDto(
                1,
                "Test Booth",
                PhotoBooths.Enum.PhotoBoothType.OPEN_AIR,
                "Test Description",
                100.0,
                PhotoBooths.Enum.PhotoBoothAvailability.AVAILABLE
            );
        }

        [Fact]
        public void GetAll_ReturnsOkWithPhotoBooths()
        {
            var photoBooths = new List<PhotoBoothDto> { CreateTestPhotoBooth() };
            _repositoryMock.Setup(r => r.GetAll()).Returns(photoBooths);

            var result = _controller.GetAll();

            var okResult = Assert.IsType<OkObjectResult>(result);
            var returnedBooths = Assert.IsAssignableFrom<IEnumerable<PhotoBoothDto>>(okResult.Value);
            Assert.Single(returnedBooths);
        }

        [Fact]
        public void GetById_ExistingId_ReturnsOkWithPhotoBooth()
        {
            var photoBooth = CreateTestPhotoBooth();
            _repositoryMock.Setup(r => r.GetById(1)).Returns(photoBooth);

            var result = _controller.GetById(1);

            var okResult = Assert.IsType<OkObjectResult>(result);
            var returnedBooth = Assert.IsType<PhotoBoothDto>(okResult.Value);
            Assert.Equal(photoBooth.BoothId, returnedBooth.BoothId);
        }

        [Fact]
        public async Task CreateBooth_ValidRequest_ReturnsCreated()
        {
            var request = new CreatePhotoBoothRequest
            {
                Name = "New Booth",
                Description = "New Description",
                HourlyRate = 150.0,
                Type = PhotoBooths.Enum.PhotoBoothType.ENCLOSED,
                LocationId = 1
            };
            var createdBooth = CreateTestPhotoBooth();
            _repositoryMock.Setup(r => r.CreateBooth(request)).ReturnsAsync(createdBooth);

            var result = await _controller.CreateBooth(request);

            var createdResult = Assert.IsType<CreatedResult>(result.Result);
            var returnedBooth = Assert.IsType<PhotoBoothDto>(createdResult.Value);
            Assert.Equal(createdBooth.BoothId, returnedBooth.BoothId);
        }

        [Fact]
        public async Task UpdateAvailability_ValidRequest_ReturnsOkWithUpdatedBooth()
        {
            var request = new UpdateBoothAvailabilityRequest
            {
                BoothId = 1,
                AvailabilityStatus = PhotoBooths.Enum.PhotoBoothAvailability.MAINTENANCE
            };
            var updatedBooth = CreateTestPhotoBooth();
            _repositoryMock.Setup(r => r.UpdateAvailability(request)).ReturnsAsync(updatedBooth);

            var result = await _controller.UpdateAvailability(request);

            var okResult = Assert.IsType<OkObjectResult>(result.Result);
            var returnedBooth = Assert.IsType<PhotoBoothDto>(okResult.Value);
            Assert.Equal(updatedBooth.BoothId, returnedBooth.BoothId);
        }

        [Fact]
        public async Task DeleteBooth_ExistingId_ReturnsOkWithDeletedBooth()
        {
            var deletedBooth = CreateTestPhotoBooth();
            _repositoryMock.Setup(r => r.DeleteBooth(1)).ReturnsAsync(deletedBooth);

            var result = await _controller.DeleteBooth(1);

            var okResult = Assert.IsType<OkObjectResult>(result.Result);
            var returnedBooth = Assert.IsType<PhotoBoothDto>(okResult.Value);
            Assert.Equal(deletedBooth.BoothId, returnedBooth.BoothId);
        }
    }
}
