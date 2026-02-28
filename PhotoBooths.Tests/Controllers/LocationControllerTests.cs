using Microsoft.AspNetCore.Mvc;
using Moq;
using PhotoBooths.Controllers;
using PhotoBooths.DTO;
using PhotoBooths.DTO.Request;
using PhotoBooths.Interfaces;

namespace PhotoBooths.Tests.Controllers
{
    public class LocationControllerTests
    {
        private readonly Mock<ILocationRepository> _repositoryMock;
        private readonly LocationController _controller;

        public LocationControllerTests()
        {
            _repositoryMock = new Mock<ILocationRepository>();
            _controller = new LocationController(_repositoryMock.Object);
        }

        private LocationDto CreateTestLocation()
        {
            return new LocationDto(
                1,
                "Test Location",
                "123 Test St",
                "Test City",
                "Test State",
                "12345",
                new List<PhotoBoothDto>()
            );
        }

        [Fact]
        public void LocationList_ReturnsOkWithLocations()
        {
            var locations = new List<LocationDto> { CreateTestLocation() };
            _repositoryMock.Setup(r => r.GetList()).Returns(locations);

            var result = _controller.LocationList();

            var okResult = Assert.IsType<OkObjectResult>(result);
            var returnedLocations = Assert.IsAssignableFrom<IEnumerable<LocationDto>>(okResult.Value);
            Assert.Single(returnedLocations);
        }

        [Fact]
        public void GetLocationById_ExistingId_ReturnsOkWithLocation()
        {
            var location = CreateTestLocation();
            _repositoryMock.Setup(r => r.GetLocationById(1)).Returns(location);

            var result = _controller.GetLocationById(1);

            var okResult = Assert.IsType<OkObjectResult>(result);
            var returnedLocation = Assert.IsType<LocationDto>(okResult.Value);
            Assert.Equal(location.LocationId, returnedLocation.LocationId);
        }

        [Fact]
        public async Task AddLocation_ValidRequest_ReturnsCreated()
        {
            var request = new CreateLocationRequest
            {
                Name = "New Location",
                Address = "456 New St",
                City = "New City",
                State = "New State",
                ZipCode = "54321"
            };
            var createdLocation = CreateTestLocation();
            _repositoryMock.Setup(r => r.CreateLocation(request)).ReturnsAsync(createdLocation);

            var result = await _controller.AddLocation(request);

            var createdResult = Assert.IsType<CreatedResult>(result.Result);
            var returnedLocation = Assert.IsType<LocationDto>(createdResult.Value);
            Assert.Equal(createdLocation.LocationId, returnedLocation.LocationId);
        }

        [Fact]
        public async Task UpdateLocation_ValidRequest_ReturnsOkWithUpdatedLocation()
        {
            var request = new UpdateLocationRequest
            {
                LocationId = 1,
                Name = "Updated Location"
            };
            var updatedLocation = CreateTestLocation();
            _repositoryMock.Setup(r => r.UpdateLocation(request)).ReturnsAsync(updatedLocation);

            var result = await _controller.UpdateLocation(request);

            var okResult = Assert.IsType<OkObjectResult>(result.Result);
            var returnedLocation = Assert.IsType<LocationDto>(okResult.Value);
            Assert.Equal(updatedLocation.LocationId, returnedLocation.LocationId);
        }

        [Fact]
        public async Task UpdateLocation_InvalidRequest_ReturnsBadRequest()
        {
            var request = new UpdateLocationRequest { LocationId = 1 };

            var result = await _controller.UpdateLocation(request);

            var badRequestResult = Assert.IsType<BadRequestObjectResult>(result.Result);
            Assert.Equal("At least one model property should be specified for update", badRequestResult.Value);
        }

        [Fact]
        public async Task DeleteLocation_ExistingId_ReturnsOkWithDeletedLocation()
        {
            var deletedLocation = CreateTestLocation();
            _repositoryMock.Setup(r => r.DeleteLocation(1)).ReturnsAsync(deletedLocation);

            var result = await _controller.DeleteLocation(1);

            var okResult = Assert.IsType<OkObjectResult>(result.Result);
            var returnedLocation = Assert.IsType<LocationDto>(okResult.Value);
            Assert.Equal(deletedLocation.LocationId, returnedLocation.LocationId);
        }
    }
}
