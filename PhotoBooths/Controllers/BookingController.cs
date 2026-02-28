using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PhotoBooths.DTO;
using PhotoBooths.DTO.Request;
using PhotoBooths.Interfaces;

namespace PhotoBooths.Controllers
{
    [Route("booking")]
    [Authorize]
    public class BookingController(IBookingRepository repository) : BaseController
    {
        [HttpGet("booth/{boothId:int:required}")]
        public ActionResult GetAllForBooth(int boothId)
        {
            return Ok(repository.GetAllForBooth(boothId));
        }

        [HttpGet("user/{userId:int:required}")]
        public ActionResult GetAllForUser(int userId)
        {
            return Ok(repository.GetAllForUser(userId));
        }

        [HttpPost]
        public async Task<ActionResult<BookingDto>> CreateBooking([FromBody] CreateBookingRequest request)
        {
            return Ok(await repository.Create(request));
        }

        [HttpDelete("{bookingId:int:required}")]
        [Authorize(Roles = "ADMINISTRATOR")]
        public async Task<ActionResult<BookingDto>> DeleteBooking(int bookingId)
        {
            return Ok(await repository.Delete(bookingId));
        }

        [HttpPut]
        [Authorize(Roles = "ADMINISTRATOR,CUSTOMER")]
        public async Task<ActionResult<BookingDto>> UpdateStatus([FromBody] UpdateBookingStatusRequest request)
        {
            return Ok(await repository.UpdateStatus(request));
        }
    }
}
