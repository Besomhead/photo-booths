using AutoMapper;
using Microsoft.EntityFrameworkCore;
using PhotoBooths.DTO;
using PhotoBooths.DTO.Request;
using PhotoBooths.Interfaces;
using PhotoBooths.Models;
using PhotoBooths.Repository.Configuration;

namespace PhotoBooths.Repository
{
    public class PhotoBoothRepository : IPhotoBoothRepository, IDisposable
    {
        private RepositoryDbContext Context;
        private Mapper Mapper;

        public PhotoBoothRepository(RepositoryDbContext context, AutoMapperConfig mapperConfig)
        {
            Context = context;
            Mapper = mapperConfig.GetMapper();
        }

        public List<PhotoBoothDto> GetAll()
        {
            return [.. Context.PhotoBooths.Select(Mapper.Map<PhotoBoothDto>)];
        }

        public PhotoBoothDto GetById(int boothId)
        {
            var booth = Context.PhotoBooths
                .Where(b => b.BoothId.Equals(boothId))
                .Select(b => new PhotoBooth
                {
                    BoothId = b.BoothId,
                    Name = b.Name,
                    Type = b.Type,
                    Description = b.Description,
                    HourlyRate = b.HourlyRate,
                    AvailabilityStatus = b.AvailabilityStatus,
                    Location = Context.Locations.Where(l => l.LocationId.Equals(b.Location.LocationId)).First(),
                    Reviews = Context.Reviews.Where(r => r.Booth.BoothId.Equals(boothId)).ToList(),
                    Bookings = Context.Bookings.Where(b => b.Booth.BoothId.Equals(boothId)).ToList(),
                })
                .FirstOrDefault();

            return Mapper.Map<PhotoBoothDto>(booth);
        }

        public async Task<PhotoBoothDto> CreateBooth(CreatePhotoBoothRequest request)
        {
            var booth = Mapper.Map<PhotoBooth>(request);
            var location = await RepositoryUtil.GetLocation(Context, request.LocationId);

            booth.Location = location;

            Context.PhotoBooths.Add(booth);
            await Save();

            return Mapper.Map<PhotoBoothDto>(booth);
        }

        public async Task<PhotoBoothDto> UpdateAvailability(UpdateBoothAvailabilityRequest request)
        {
            var booth = await RepositoryUtil.GetPhotoBooth(Context, request.BoothId);

            booth.AvailabilityStatus = request.AvailabilityStatus;

            Context.Entry<PhotoBooth>(booth).State = EntityState.Modified;
            await Save();

            return Mapper.Map<PhotoBoothDto>(booth);
        }

        public async Task<PhotoBoothDto> DeleteBooth(int boothId)
        {
            var booth = await RepositoryUtil.GetPhotoBooth(Context, boothId);

            Context.PhotoBooths.Remove(booth);
            await Save();

            return Mapper.Map<PhotoBoothDto>(booth);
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
