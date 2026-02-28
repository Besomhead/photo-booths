using PhotoBooths.DTO;
using PhotoBooths.DTO.Request;

namespace PhotoBooths.Interfaces
{
    public interface IPhotoBoothRepository : IDisposable
    {
        public Task<PhotoBoothDto> CreateBooth(CreatePhotoBoothRequest request);
        public Task<PhotoBoothDto> DeleteBooth(int boothId);
        List<PhotoBoothDto> GetAll();
        PhotoBoothDto GetById(int boothId);
        public Task<int> Save();
        public Task<PhotoBoothDto> UpdateAvailability(UpdateBoothAvailabilityRequest request);
    }
}
