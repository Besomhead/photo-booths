using AutoMapper;
using Microsoft.EntityFrameworkCore;
using PhotoBooths.DTO;
using PhotoBooths.DTO.Request;
using PhotoBooths.Interfaces;
using PhotoBooths.Models;
using PhotoBooths.Repository.Configuration;

namespace PhotoBooths.Repository
{
    public class BookingRepository : IBookingRepository, IDisposable
    {
        private RepositoryDbContext Context;
        private Mapper Mapper;

        public BookingRepository(RepositoryDbContext context, AutoMapperConfig mapperConfig)
        {
            Context = context;
            Mapper = mapperConfig.GetMapper();
        }

        public List<BookingDto> GetAllForBooth(int boothId)
        {
            return [.. Context.Bookings
                .Include(b => b.User)
                .Where(b => b.Booth.BoothId.Equals(boothId))
                .Select(Mapper.Map<BookingDto>)];
        }

        public List<BookingDto> GetAllForUser(int userId)
        {
            return [.. Context.Bookings
                .Include(b => b.Booth)
                .Where(b => b.User.UserId.Equals(userId))
                .Select(Mapper.Map<BookingDto>)];
        }

        public async Task<BookingDto> Create(CreateBookingRequest request)
        {
            var booking = Mapper.Map<Booking>(request);
            var user = await RepositoryUtil.GetUser(Context, request.UserId);
            var booth = await RepositoryUtil.GetPhotoBooth(Context, request.BoothId);

            booking.User = user;
            booking.Booth = booth;

            Context.Bookings.Add(booking);
            await Save();

            return Mapper.Map<BookingDto>(booking);
        }

        public async Task<BookingDto> Delete(int bookingId)
        {
            var booking = await RepositoryUtil.GetBooking(Context, bookingId);

            Context.Bookings.Remove(booking);
            await Save();

            return Mapper.Map<BookingDto>(booking);
        }

        public async Task<BookingDto> UpdateStatus(UpdateBookingStatusRequest request)
        {
            var booking = await RepositoryUtil.GetBooking(Context, request.BookingId);

            booking.Status = request.BookingStatus;

            Context.Entry<Booking>(booking).State = EntityState.Modified;
            await Save();

            return Mapper.Map<BookingDto>(booking);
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
