using AutoMapper;
using Microsoft.EntityFrameworkCore;
using PhotoBooths.DTO;
using PhotoBooths.DTO.Request;
using PhotoBooths.Interfaces;
using PhotoBooths.Models;
using PhotoBooths.Repository.Configuration;

namespace PhotoBooths.Repository
{
    public class LocationRepository : ILocationRepository, IDisposable
    {
        private RepositoryDbContext Context;
        private Mapper Mapper;

        public LocationRepository(RepositoryDbContext context, AutoMapperConfig mapperConfig)
        {
            Context = context;
            Mapper = mapperConfig.GetMapper();
        }

        public List<LocationDto> GetList()
        {
            return Context.Locations
                .Select(l => new LocationDto(
                    l.LocationId,
                    l.Name,
                    l.Address,
                    l.City,
                    l.State,
                    l.ZipCode,
                    new List<PhotoBoothDto>()
                )
                {
                    BoothCount = Context.PhotoBooths.Count(b => b.Location.LocationId == l.LocationId)
                })
                .ToList();
        }

        public LocationDto GetLocationById(int locationId)
        {
            var location = Context.Locations
                .Where(l => l.LocationId.Equals(locationId))
                .Select(l => new Location
                {
                    LocationId = l.LocationId,
                    Name = l.Name,
                    Address = l.Address,
                    City = l.City,
                    State = l.State,
                    ZipCode = l.ZipCode,
                    Booths = Context.PhotoBooths.Where(b => b.Location.LocationId.Equals(locationId)).ToList()
                })
                .FirstOrDefault();

            return Mapper.Map<LocationDto>(location);
        }

        public async Task<LocationDto> CreateLocation(CreateLocationRequest request)
        {
            var location = Mapper.Map<Location>(request);

            Context.Locations.Add(location);
            await Save();

            return Mapper.Map<LocationDto>(location);
        }

        public async Task<LocationDto> UpdateLocation(UpdateLocationRequest request)
        {
            var location = await RepositoryUtil.GetLocation(Context, request.LocationId);

            request.Update(location);

            Context.Entry<Location>(location).State = EntityState.Modified;
            await Save();

            return Mapper.Map<LocationDto>(location);
        }

        public async Task<LocationDto> DeleteLocation(int locationId)
        {
            var location = await RepositoryUtil.GetLocation(Context, locationId);

            Context.Locations.Remove(location);
            await Save();

            return Mapper.Map<LocationDto>(location);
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
