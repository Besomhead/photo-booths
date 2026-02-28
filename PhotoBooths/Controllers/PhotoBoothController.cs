using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PhotoBooths.DTO;
using PhotoBooths.DTO.Request;
using PhotoBooths.Interfaces;
using Swashbuckle.AspNetCore.Annotations;

namespace PhotoBooths.Controllers
{
    [Route("booth")]
    [Authorize]
    public class PhotoBoothController(IPhotoBoothRepository repository) : BaseController
    {
        [HttpGet]
        [SwaggerOperation(Summary = "Get all photo booths")]
        public ActionResult GetAll()
        {
            return Ok(repository.GetAll());
        }

        [HttpGet("{boothId:int:required}")]
        public ActionResult GetById(int boothId)
        {
            return Ok(repository.GetById(boothId));
        }

        [HttpPost]
        [Authorize(Roles = "ADMINISTRATOR")]
        public async Task<ActionResult<PhotoBoothDto>> CreateBooth([FromBody] CreatePhotoBoothRequest request)
        {
            return Created(nameof(GetById), await repository.CreateBooth(request));
        }

        [HttpPut("availability")]
        [Authorize(Roles = "ADMINISTRATOR")]
        public async Task<ActionResult<PhotoBoothDto>> UpdateAvailability([FromBody] UpdateBoothAvailabilityRequest request)
        {
            return Ok(await repository.UpdateAvailability(request));
        }

        [HttpDelete("{boothId:int:required}")]
        [Authorize(Roles = "ADMINISTRATOR")]
        public async Task<ActionResult<PhotoBoothDto>> DeleteBooth(int boothId)
        {
            return Ok(await repository.DeleteBooth(boothId));
        }
    }
}
