using PhotoBooths.DTO;
using PhotoBooths.DTO.Request;

namespace PhotoBooths.Interfaces
{
    public interface IBoothReviewRepository : IDisposable
    {
        public Task<BoothReviewDto> CreateReview(CreateBoothReviewRequest request);
        public Task<BoothReviewDto> DeleteReview(int reviewId);
        public List<BoothReviewDto> GetAllForBooth(int boothId);
        public List<BoothReviewDto> GetAllWithRating(double rating);
        public Task<int> Save();
        public Task<BoothReviewDto> UpdateReview(UpdateBoothReviewRequest request);
    }
}
