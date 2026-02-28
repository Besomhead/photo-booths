using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PhotoBooths.DTO;
using PhotoBooths.DTO.Request;
using PhotoBooths.Interfaces;

namespace PhotoBooths.Controllers
{
    [Route("location")]
    [Authorize]
    public class LocationController(ILocationRepository repository) : BaseController
    {

        [HttpGet]
        public ActionResult LocationList()
        {
            return Ok(repository.GetList());
        }

        [HttpGet("{locationId:int:required}")]
        public ActionResult GetLocationById(int locationId)
        {
            return Ok(repository.GetLocationById(locationId));
        }

        [HttpPost]
        [Authorize(Roles = "ADMINISTRATOR")]
        public async Task<ActionResult<LocationDto>> AddLocation([FromBody] CreateLocationRequest request)
        {
            return Created(nameof(GetLocationById), await repository.CreateLocation(request));
        }

        [HttpPut]
        [Authorize(Roles = "ADMINISTRATOR")]
        public async Task<ActionResult<LocationDto>> UpdateLocation([FromBody] UpdateLocationRequest request)
        {
            if (!request.IsValid())
            {
                return BadRequest("At least one model property should be specified for update");
            }
            return Ok(await repository.UpdateLocation(request));
        }

        [HttpDelete("{locationId:int:required}")]
        [Authorize(Roles = "ADMINISTRATOR")]
        public async Task<ActionResult<LocationDto>> DeleteLocation(int locationId)
        {
            return Ok(await repository.DeleteLocation(locationId));
        }
    }
}
