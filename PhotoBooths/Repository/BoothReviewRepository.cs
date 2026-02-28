using AutoMapper;
using Microsoft.EntityFrameworkCore;
using PhotoBooths.DTO;
using PhotoBooths.DTO.Request;
using PhotoBooths.Interfaces;
using PhotoBooths.Models;
using PhotoBooths.Repository.Configuration;

namespace PhotoBooths.Repository
{
    public class BoothReviewRepository : IBoothReviewRepository, IDisposable
    {
        private RepositoryDbContext Context;
        private Mapper Mapper;

        public BoothReviewRepository(RepositoryDbContext context, AutoMapperConfig mapperConfig)
        {
            Context = context;
            Mapper = mapperConfig.GetMapper();
        }

        public List<BoothReviewDto> GetAllForBooth(int boothId)
        {
            return [ ..Context.Reviews
                .Include(r => r.User)
                .Where(r => r.Booth.BoothId.Equals(boothId))
                .Select(Mapper.Map<BoothReviewDto>)];

        }

        public List<BoothReviewDto> GetAllWithRating(double rating)
        {
            return [ ..Context.Reviews
                .Where(r => r.Rating >= rating)
                .Select(Mapper.Map<BoothReviewDto>)];
        }

        public async Task<BoothReviewDto> CreateReview(CreateBoothReviewRequest request)
        {
            var review = Mapper.Map<BoothReview>(request);
            var user = await RepositoryUtil.GetUser(Context, request.UserId);
            var booth = await RepositoryUtil.GetPhotoBooth(Context, request.BoothId);

            review.User = user;
            review.Booth = booth;

            Context.Reviews.Add(review);
            await Save();

            return Mapper.Map<BoothReviewDto>(review);
        }

        public async Task<BoothReviewDto> UpdateReview(UpdateBoothReviewRequest request)
        {
            var review = await RepositoryUtil.GetReview(Context, request.ReviewId);

            if (request.Rating.HasValue)
            {
                review.Rating = request.Rating.Value;
            }
            if (!string.IsNullOrWhiteSpace(request.Comment))
            {
                review.Comment = request.Comment;
            }

            Context.Entry<BoothReview>(review).State = EntityState.Modified;
            await Save();

            return Mapper.Map<BoothReviewDto>(review);
        }

        public async Task<BoothReviewDto> DeleteReview(int reviewId)
        {
            var review = await RepositoryUtil.GetReview(Context, reviewId);

            Context.Reviews.Remove(review);
            await Save();

            return Mapper.Map<BoothReviewDto>(review);
        }

        public async Task<int> Save()
        {
            return await Context.SaveChangesAsync();
        }

        private bool disposed = false;

        protected virtual void Dispose(bool disposing)
        {
            if (!disposed)
            {
                if (disposing)
                {
                    Context.Dispose();
                }
            }
            this.disposed = true;
        }

        public void Dispose()
        {
            Dispose(true);
            GC.SuppressFinalize(this);
        }
    }
}
