using Microsoft.AspNetCore.Mvc;
using Moq;
using PhotoBooths.Controllers;
using PhotoBooths.DTO;
using PhotoBooths.DTO.Request;
using PhotoBooths.Interfaces;

namespace PhotoBooths.Tests.Controllers
{
    public class BookingControllerTests
    {
        private readonly Mock<IBookingRepository> _repositoryMock;
        private readonly BookingController _controller;

        public BookingControllerTests()
        {
            _repositoryMock = new Mock<IBookingRepository>();
            _controller = new BookingController(_repositoryMock.Object);
        }

        private BookingDto CreateTestBooking()
        {
            return new BookingDto(
                1,
                DateTime.UtcNow,
                DateTime.UtcNow.AddHours(2),
                200.0,
                PhotoBooths.Enum.BookingStatus.PENDING,
                new UserDto(1, "John", "Doe", "john@example.com", "", "1234567890", "123 Test St", new List<string> { "CUSTOMER" }),
                new PhotoBoothDto(1, "Test Booth", PhotoBooths.Enum.PhotoBoothType.OPEN_AIR, "Description", 100.0, PhotoBooths.Enum.PhotoBoothAvailability.AVAILABLE)
            );
        }

        [Fact]
        public void GetAllForBooth_ReturnsOkWithBookings()
        {
            var bookings = new List<BookingDto> { CreateTestBooking() };
            _repositoryMock.Setup(r => r.GetAllForBooth(1)).Returns(bookings);

            var result = _controller.GetAllForBooth(1);

            var okResult = Assert.IsType<OkObjectResult>(result);
            var returnedBookings = Assert.IsAssignableFrom<IEnumerable<BookingDto>>(okResult.Value);
            Assert.Single(returnedBookings);
        }

        [Fact]
        public void GetAllForUser_ReturnsOkWithBookings()
        {
            var bookings = new List<BookingDto> { CreateTestBooking() };
            _repositoryMock.Setup(r => r.GetAllForUser(1)).Returns(bookings);

            var result = _controller.GetAllForUser(1);

            var okResult = Assert.IsType<OkObjectResult>(result);
            var returnedBookings = Assert.IsAssignableFrom<IEnumerable<BookingDto>>(okResult.Value);
            Assert.Single(returnedBookings);
        }

        [Fact]
        public async Task CreateBooking_ValidRequest_ReturnsOkWithBooking()
        {
            var request = new CreateBookingRequest
            {
                UserId = 1,
                BoothId = 1,
                StartDateTime = DateTime.UtcNow,
                EndDateTime = DateTime.UtcNow.AddHours(2),
                TotalCost = 200.0
            };
            var createdBooking = CreateTestBooking();
            _repositoryMock.Setup(r => r.Create(request)).ReturnsAsync(createdBooking);

            var result = await _controller.CreateBooking(request);

            var okResult = Assert.IsType<OkObjectResult>(result.Result);
            var returnedBooking = Assert.IsType<BookingDto>(okResult.Value);
            Assert.Equal(createdBooking.BookingId, returnedBooking.BookingId);
        }

        [Fact]
        public async Task DeleteBooking_ExistingId_ReturnsOkWithDeletedBooking()
        {
            var deletedBooking = CreateTestBooking();
            _repositoryMock.Setup(r => r.Delete(1)).ReturnsAsync(deletedBooking);

            var result = await _controller.DeleteBooking(1);

            var okResult = Assert.IsType<OkObjectResult>(result.Result);
            var returnedBooking = Assert.IsType<BookingDto>(okResult.Value);
            Assert.Equal(deletedBooking.BookingId, returnedBooking.BookingId);
        }

        [Fact]
        public async Task UpdateStatus_ValidRequest_ReturnsOkWithUpdatedBooking()
        {
            var request = new UpdateBookingStatusRequest
            {
                BookingId = 1,
                BookingStatus = PhotoBooths.Enum.BookingStatus.CONFIRMED
            };
            var updatedBooking = CreateTestBooking();
            _repositoryMock.Setup(r => r.UpdateStatus(request)).ReturnsAsync(updatedBooking);

            var result = await _controller.UpdateStatus(request);

            var okResult = Assert.IsType<OkObjectResult>(result.Result);
            var returnedBooking = Assert.IsType<BookingDto>(okResult.Value);
            Assert.Equal(updatedBooking.BookingId, returnedBooking.BookingId);
        }
    }
}
