using PhotoBooths.Exceptions;
using PhotoBooths.Models;

namespace PhotoBooths.Repository
{
    public class RepositoryUtil
    {
        public static async Task<Location> GetLocation(RepositoryDbContext context, int locationId)
        {
            return await context.Locations.FindAsync(locationId)
                ?? throw new NotFoundException(string.Format("Location with locationId = {0} not found", locationId));
        }

        public static async Task<PhotoBooth> GetPhotoBooth(RepositoryDbContext context, int boothId)
        {
            return await context.PhotoBooths.FindAsync(boothId)
                ?? throw new NotFoundException(string.Format("PhotoBooth with boothId = {0} not found", boothId));
        }
        public static async Task<Booking> GetBooking(RepositoryDbContext context, int bookingId)
        {
            return await context.Bookings.FindAsync(bookingId)
                ?? throw new NotFoundException(string.Format("Booking with bookingId = {0} not found", bookingId));
        }

        public static async Task<BoothReview> GetReview(RepositoryDbContext context, int reviewId)
        {
            return await context.Reviews.FindAsync(reviewId)
                ?? throw new NotFoundException(string.Format("BoothReview with reviewId = {0} not found", reviewId));
        }

        public static async Task<User> GetUser(RepositoryDbContext context, int userId)
        {
            return await context.Users.FindAsync(userId)
                ?? throw new NotFoundException(string.Format("User with userId = {0} not found", userId));
        }
    }
}
