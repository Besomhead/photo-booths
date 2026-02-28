using PhotoBooths.DTO;
using PhotoBooths.DTO.Request;

namespace PhotoBooths.Interfaces
{
    public interface ILocationRepository : IDisposable
    {
        public Task<LocationDto> CreateLocation(CreateLocationRequest request);
        public Task<LocationDto> DeleteLocation(int locationId);
        public List<LocationDto> GetList();

        public LocationDto GetLocationById(int locationId);
        public Task<int> Save();
        public Task<LocationDto> UpdateLocation(UpdateLocationRequest request);
    }
}
