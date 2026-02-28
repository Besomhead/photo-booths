using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PhotoBooths.DTO;
using PhotoBooths.DTO.Request;
using PhotoBooths.Interfaces;

namespace PhotoBooths.Controllers
{
    [Route("review")]
    [Authorize]
    public class BoothReviewController(IBoothReviewRepository repository) : BaseController
    {
        [HttpGet("booth/{boothId:int:required}")]
        public ActionResult GetAllForBooth(int boothId)
        {
            return Ok(repository.GetAllForBooth(boothId));
        }

        [HttpGet("rating/{rating:double:required}")]
        public ActionResult GetAllWithRating(double rating)
        {
            return Ok(repository.GetAllWithRating(rating));
        }

        [HttpPost]
        public async Task<ActionResult<BoothReviewDto>> CreateReview([FromBody] CreateBoothReviewRequest request)
        {
            return Ok(await repository.CreateReview(request));
        }

        [HttpPut]
        public async Task<ActionResult<BoothReviewDto>> UpdateReview([FromBody] UpdateBoothReviewRequest request)
        {
            if (!request.Rating.HasValue && string.IsNullOrWhiteSpace(request.Comment))
            {
                return BadRequest("At least one request property should be specified");
            }
            return Ok(await repository.UpdateReview(request));
        }

        [HttpDelete("{reviewId:int:required}")]
        [Authorize(Roles = "ADMINISTRATOR")]
        public async Task<ActionResult<BoothReviewDto>> DeleteReview(int reviewId)
        {
            return Ok(await repository.DeleteReview(reviewId));
        }
    }
}
